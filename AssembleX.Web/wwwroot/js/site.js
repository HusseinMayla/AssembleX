// AssembleX Global Client JavaScript Framework

// =========================================================================
// 1. Toast Notification System
// =========================================================================
function showToast(message, type = 'success', title = 'AssembleX') {
    const container = document.getElementById('globalToastContainer');
    if (!container) return;

    const bgClass = type === 'success' ? 'text-bg-success' : type === 'danger' ? 'text-bg-danger' : type === 'warning' ? 'text-bg-warning' : 'text-bg-primary';
    const icon = type === 'success' ? 'bi-check-circle-fill' : type === 'danger' ? 'bi-exclamation-triangle-fill' : 'bi-info-circle-fill';

    const toastId = 'toast_' + Date.now();
    const toastHtml = `
        <div id="${toastId}" class="toast align-items-center ${bgClass} border-0 shadow-lg mb-2" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body d-flex align-items-center gap-2">
                    <i class="bi ${icon} fs-5"></i>
                    <div>
                        <div class="fw-bold small">${title}</div>
                        <div class="small">${message}</div>
                    </div>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        </div>
    `;

    container.insertAdjacentHTML('beforeend', toastHtml);
    const toastEl = document.getElementById(toastId);
    if (toastEl && window.bootstrap) {
        const bsToast = new bootstrap.Toast(toastEl, { delay: 3500 });
        bsToast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    }
}

// =========================================================================
// 2. Quick Cart / Scratchpad Manager
// =========================================================================
const CART_STORAGE_KEY = 'assemblex_quick_cart';

function getCart() {
    try {
        const data = localStorage.getItem(CART_STORAGE_KEY);
        return data ? JSON.parse(data) : [];
    } catch (e) {
        return [];
    }
}

function saveCart(cart) {
    try {
        localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(cart));
        updateCartBadge();
        renderCartOffcanvas();
    } catch (e) {
        console.error('Failed to save cart to localStorage', e);
    }
}

function addToCart(component) {
    const cart = getCart();
    const existing = cart.find(item => item.id === component.id);
    if (existing) {
        existing.quantity = (existing.quantity || 1) + 1;
    } else {
        cart.push({
            id: component.id,
            modelName: component.modelName,
            categoryName: component.categoryName || 'Component',
            categorySlug: component.categorySlug || '',
            basePrice: parseFloat(component.basePrice || 0),
            imageUrl: component.imageUrl || '',
            quantity: 1
        });
    }
    saveCart(cart);
    showToast(`Added <strong>${component.modelName}</strong> to Quick Cart.`, 'success', 'Cart Updated');
}

function removeFromCart(componentId) {
    let cart = getCart();
    cart = cart.filter(item => item.id !== componentId);
    saveCart(cart);
}

function clearCart() {
    saveCart([]);
    showToast('Quick Cart scratchpad cleared.', 'info');
}

function updateCartBadge() {
    const cart = getCart();
    const totalCount = cart.reduce((sum, item) => sum + (item.quantity || 1), 0);
    const badges = document.querySelectorAll('#navCartCount, .cart-count-badge');
    badges.forEach(b => {
        b.textContent = totalCount;
        b.style.display = totalCount > 0 ? 'inline-block' : 'none';
    });
}

function renderCartOffcanvas() {
    const cart = getCart();
    const emptyState = document.getElementById('cartEmptyState');
    const itemsList = document.getElementById('cartItemsList');
    const footer = document.getElementById('cartFooter');
    const subtitle = document.getElementById('cartItemsSubtitle');
    const totalPriceEl = document.getElementById('cartTotalPrice');

    if (!itemsList) return;

    if (cart.length === 0) {
        if (emptyState) emptyState.classList.remove('d-none');
        if (itemsList) itemsList.classList.add('d-none');
        if (footer) footer.classList.add('d-none');
        if (subtitle) subtitle.textContent = '0 parts saved';
        return;
    }

    if (emptyState) emptyState.classList.add('d-none');
    if (itemsList) itemsList.classList.remove('d-none');
    if (footer) footer.classList.remove('d-none');

    const totalCount = cart.reduce((sum, item) => sum + (item.quantity || 1), 0);
    if (subtitle) subtitle.textContent = `${totalCount} ${totalCount === 1 ? 'part' : 'parts'} saved`;

    let totalCost = 0;
    itemsList.innerHTML = cart.map(item => {
        const itemTotal = item.basePrice * (item.quantity || 1);
        totalCost += itemTotal;
        return `
            <div class="d-flex align-items-center gap-3 p-2 mb-2 rounded-3 cart-item-row bg-dark-subtle border border-secondary-subtle">
                <img src="${item.imageUrl || '/images/placeholder.svg'}" class="rounded bg-black p-1 object-fit-contain" style="width: 42px; height: 42px;" onerror="this.onerror=null; this.src='/images/placeholder.svg';" alt="" />
                <div class="flex-grow-1 min-w-0">
                    <div class="fw-semibold text-white small text-truncate" title="${item.modelName}">${item.modelName}</div>
                    <div class="d-flex justify-content-between align-items-center small">
                        <span class="text-secondary" style="font-size: 0.75rem;">${item.categoryName}</span>
                        <span class="text-success fw-bold mono-font">$${item.basePrice.toFixed(2)}</span>
                    </div>
                </div>
                <button type="button" class="btn btn-link text-secondary hover-danger p-1" onclick="removeFromCart(${item.id})" title="Remove item">
                    <i class="bi bi-trash"></i>
                </button>
            </div>
        `;
    }).join('');

    if (totalPriceEl) {
        totalPriceEl.textContent = '$' + totalCost.toFixed(2);
    }
}

function convertCartToRig() {
    const cart = getCart();
    if (cart.length === 0) {
        showToast('Your cart is empty. Add parts first!', 'warning');
        return;
    }

    // Direct user to Dashboard create with cart payload or builder
    sessionStorage.setItem('assemblex_cart_converted_items', JSON.stringify(cart));
    window.location.href = '/dashboard/builds?fromCart=true';
}

// =========================================================================
// 3. Hardware Comparison Floating Tray Manager
// =========================================================================
const COMPARE_STORAGE_KEY = 'assemblex_compare_parts';

function getCompareParts() {
    try {
        const data = sessionStorage.getItem(COMPARE_STORAGE_KEY);
        return data ? JSON.parse(data) : [];
    } catch (e) {
        return [];
    }
}

function saveCompareParts(parts) {
    try {
        sessionStorage.setItem(COMPARE_STORAGE_KEY, JSON.stringify(parts));
        renderCompareTray();
    } catch (e) {
        console.error('Failed to save compare parts', e);
    }
}

function toggleComparePart(component) {
    let parts = getCompareParts();
    const existingIndex = parts.findIndex(p => p.id === component.id);

    if (existingIndex >= 0) {
        parts.splice(existingIndex, 1);
        showToast(`Removed <strong>${component.modelName}</strong> from comparison.`, 'info');
    } else {
        if (parts.length >= 4) {
            showToast('You can compare a maximum of 4 components at once.', 'warning');
            return;
        }
        parts.push({
            id: component.id,
            modelName: component.modelName,
            categoryName: component.categoryName || '',
            categorySlug: component.categorySlug || '',
            basePrice: parseFloat(component.basePrice || 0),
            imageUrl: component.imageUrl || ''
        });
        showToast(`Added <strong>${component.modelName}</strong> to comparison.`, 'success', 'Compare Tray');
    }

    saveCompareParts(parts);
}

function removeComparePart(id) {
    let parts = getCompareParts();
    parts = parts.filter(p => p.id !== id);
    saveCompareParts(parts);
}

function clearCompare() {
    saveCompareParts([]);
}

function renderCompareTray() {
    const tray = document.getElementById('compareTray');
    const chipsContainer = document.getElementById('compareTrayChips');
    const countEl = document.getElementById('compareTrayCount');

    if (!tray || !chipsContainer) return;

    const parts = getCompareParts();
    if (parts.length === 0) {
        tray.classList.add('d-none');
        return;
    }

    tray.classList.remove('d-none');
    if (countEl) countEl.textContent = `${parts.length} of 4 parts selected`;

    chipsContainer.innerHTML = parts.map(p => `
        <span class="compare-chip">
            <img src="${p.imageUrl}" style="width: 20px; height: 20px;" class="rounded object-fit-contain bg-black" onerror="this.style.display='none';" />
            <span class="text-truncate" style="max-width: 140px;">${p.modelName}</span>
            <button type="button" class="btn-close btn-close-white" style="font-size: 0.55rem;" onclick="removeComparePart(${p.id})"></button>
        </span>
    `).join('');
}

// =========================================================================
// 4. "Add to Build" Non-Intrusive Modal Handler
// =========================================================================
let currentSelectedComponentForBuild = null;

async function openAddToBuildModal(component) {
    currentSelectedComponentForBuild = component;

    const modalEl = document.getElementById('addToBuildModal');
    if (!modalEl || !window.bootstrap) return;

    // Set component preview in modal
    const compImg = document.getElementById('modalCompImg');
    const compName = document.getElementById('modalCompName');
    const compCategory = document.getElementById('modalCompCategory');
    const compPrice = document.getElementById('modalCompPrice');

    if (compImg) compImg.src = component.imageUrl || '/images/placeholder.svg';
    if (compName) compName.textContent = component.modelName;
    if (compCategory) compCategory.textContent = component.categoryName || '';
    if (compPrice) compPrice.textContent = '$' + parseFloat(component.basePrice || 0).toFixed(2);

    const container = document.getElementById('userBuildsListContainer');
    if (container) {
        container.innerHTML = `
            <div class="text-center py-3 text-secondary">
                <div class="spinner-border spinner-border-sm text-primary me-2" role="status"></div>
                <span>Loading your custom builds...</span>
            </div>
        `;
    }

    const modal = new bootstrap.Modal(modalEl);
    modal.show();

    // Fetch user builds from API
    try {
        const response = await fetch('/marketplace/api/user-builds');
        if (response.ok) {
            const builds = await response.json();
            if (container) {
                if (builds.length === 0) {
                    container.innerHTML = `
                        <div class="p-3 bg-black bg-opacity-30 rounded-3 text-center small text-secondary">
                            You haven't created any custom builds yet. Create one below or add to your scratchpad!
                        </div>
                    `;
                } else {
                    container.innerHTML = builds.map((b, index) => `
                        <div class="p-3 bg-dark-subtle rounded-3 border border-secondary-subtle">
                            <div class="form-check">
                                <input class="form-check-input" type="radio" name="targetBuildOption" id="buildOpt_${b.id}" value="${b.id}" ${index === 0 ? 'checked' : ''}>
                                <label class="form-check-label d-flex justify-content-between align-items-center w-100" for="buildOpt_${b.id}">
                                    <span class="fw-semibold text-white text-truncate" style="max-width: 220px;">${b.buildName}</span>
                                    <span class="badge bg-secondary-subtle text-secondary-emphasis mono-font">$${b.totalPrice.toFixed(2)} &bull; ${b.totalWattage}W</span>
                                </label>
                            </div>
                        </div>
                    `).join('');
                }
            }
        } else {
            if (container) {
                container.innerHTML = `
                    <div class="p-3 bg-black bg-opacity-30 rounded-3 text-center small text-secondary">
                        Sign in to save directly to a persistent PC build, or save to your Quick Cart below.
                    </div>
                `;
            }
        }
    } catch (err) {
        if (container) {
            container.innerHTML = `<div class="text-danger small">Failed to load builds.</div>`;
        }
    }
}

// =========================================================================
// 5. Global Initializations & Event Listeners
// =========================================================================
document.addEventListener('DOMContentLoaded', () => {
    // Initial Render of Cart and Compare Tray
    updateCartBadge();
    renderCartOffcanvas();
    renderCompareTray();

    // Auto-open Create Build Wizard if query param present
    const urlParams = new URLSearchParams(window.location.search);
    if (urlParams.get('openWizard') === 'true' || urlParams.get('fromCart') === 'true') {
        const modalEl = document.getElementById('createBuildModal');
        if (modalEl && window.bootstrap) {
            const modalInstance = bootstrap.Modal.getInstance(modalEl) || new bootstrap.Modal(modalEl);
            modalInstance.show();
        }
    }

    // Convert Cart Button
    const convertBtn = document.getElementById('convertCartToRigBtn');
    if (convertBtn) {
        convertBtn.addEventListener('click', convertCartToRig);
    }

    // Clear Cart Button
    const clearBtn = document.getElementById('clearCartBtn');
    if (clearBtn) {
        clearBtn.addEventListener('click', clearCart);
    }

    // Compare Tray Buttons
    const clearCompBtn = document.getElementById('clearCompareTrayBtn');
    if (clearCompBtn) {
        clearCompBtn.addEventListener('click', clearCompare);
    }

    const launchCompBtn = document.getElementById('launchCompareBtn');
    if (launchCompBtn) {
        launchCompBtn.addEventListener('click', () => {
            const parts = getCompareParts();
            if (parts.length < 2) {
                showToast('Please select at least 2 hardware components to compare.', 'warning');
                return;
            }
            const ids = parts.map(p => p.id).join(',');
            window.location.href = `/marketplace/compare?ids=${ids}`;
        });
    }

    // Radio toggle for new build input in Add to Build modal
    document.addEventListener('change', (e) => {
        if (e.target && e.target.name === 'targetBuildOption') {
            const inputGroup = document.getElementById('newBuildInputGroup');
            if (inputGroup) {
                if (e.target.value === 'new_build') {
                    inputGroup.classList.remove('d-none');
                    const nameInput = document.getElementById('newBuildNameInput');
                    if (nameInput) nameInput.focus();
                } else {
                    inputGroup.classList.add('d-none');
                }
            }
        }
    });

    // Confirm Add to Build Modal Button
    const confirmAddBtn = document.getElementById('confirmAddToBuildBtn');
    if (confirmAddBtn) {
        confirmAddBtn.addEventListener('click', async () => {
            if (!currentSelectedComponentForBuild) return;

            const selectedRadio = document.querySelector('input[name="targetBuildOption"]:checked');
            if (!selectedRadio) {
                showToast('Please select a target destination or cart.', 'warning');
                return;
            }

            const targetVal = selectedRadio.value;
            if (targetVal === 'new_build') {
                const nameInput = document.getElementById('newBuildNameInput');
                const buildName = nameInput && nameInput.value.trim() ? nameInput.value.trim() : 'Custom Rig ' + new Date().toLocaleDateString();
                
                try {
                    const response = await fetch('/marketplace/api/create-build-with-part', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({
                            buildName: buildName,
                            componentId: currentSelectedComponentForBuild.id
                        })
                    });
                    const result = await response.json();
                    if (result.success) {
                        const modalEl = document.getElementById('addToBuildModal');
                        if (modalEl && window.bootstrap) bootstrap.Modal.getInstance(modalEl)?.hide();
                        showToast(`Created new rig <strong>${buildName}</strong> with ${currentSelectedComponentForBuild.modelName}!`, 'success', 'Rig Created');
                    } else {
                        showToast(result.message || 'Failed to create build.', 'danger');
                    }
                } catch (e) {
                    showToast('Failed to create build. Are you signed in?', 'danger');
                }
            } else {
                const buildId = parseInt(targetVal);
                try {
                    const response = await fetch('/marketplace/api/add-part-to-build', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({
                            buildId: buildId,
                            componentId: currentSelectedComponentForBuild.id
                        })
                    });
                    const result = await response.json();
                    if (result.success) {
                        const modalEl = document.getElementById('addToBuildModal');
                        if (modalEl && window.bootstrap) bootstrap.Modal.getInstance(modalEl)?.hide();
                        showToast(`Added <strong>${currentSelectedComponentForBuild.modelName}</strong> to build!`, 'success', 'Part Added');
                    } else {
                        showToast(result.message || 'Failed to add part to build.', 'danger');
                    }
                } catch (e) {
                    showToast('Failed to add part to build.', 'danger');
                }
            }
        });
    }
});

// Helper Credentials Autofill
function fillCredentials(email, password) {
    const emailInput = document.querySelector('input[name="Email"]') || document.querySelector('input[type="email"]');
    const passwordInput = document.querySelector('input[name="Password"]') || document.querySelector('input[type="password"]');

    if (emailInput) emailInput.value = email;
    if (passwordInput) passwordInput.value = password;
}

// Copy Share Link Helper
function copyShareCode(code) {
    const fullUrl = window.location.origin + '/builds/' + code;
    navigator.clipboard.writeText(fullUrl).then(() => {
        showToast('Build share link copied to clipboard: ' + fullUrl, 'success', 'Share Link Copied');
    }).catch(() => {
        prompt('Copy your build link:', fullUrl);
    });
}
