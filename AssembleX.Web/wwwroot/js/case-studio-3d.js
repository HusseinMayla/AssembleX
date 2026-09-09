/**
 * AssembleX - Interactive 3D PC Case Studio Engine
 * Fullscreen Procedural 3D WebGL Rig Builder & Interactive Workstation
 */

(function () {
    class SimpleOrbitControls {
        constructor(camera, domElement) {
            this.camera = camera;
            this.domElement = domElement;
            this.enabled = true;
            this.target = new THREE.Vector3(0, 0, 0);
            this.minDistance = 8;
            this.maxDistance = 55;
            this.enableDamping = true;
            this.dampingFactor = 0.08;

            this.spherical = new THREE.Spherical();
            this.sphericalDelta = new THREE.Spherical();
            this.scale = 1;
            this.isDragging = false;
            this.previousMousePosition = { x: 0, y: 0 };
            this.pointerDownPos = { x: 0, y: 0 };

            this.touchStartDist = 0;
            this.updateSphericalFromCamera();
            this.bindEvents();
        }

        updateSphericalFromCamera() {
            const offset = new THREE.Vector3().copy(this.camera.position).sub(this.target);
            this.spherical.setFromVector3(offset);
        }

        bindEvents() {
            this.domElement.addEventListener('pointerdown', (e) => {
                if (!this.enabled) return;
                this.isDragging = true;
                this.previousMousePosition = { x: e.clientX, y: e.clientY };
                this.pointerDownPos = { x: e.clientX, y: e.clientY };
            });

            window.addEventListener('pointermove', (e) => {
                if (!this.enabled || !this.isDragging) return;
                const deltaX = e.clientX - this.previousMousePosition.x;
                const deltaY = e.clientY - this.previousMousePosition.y;

                // Calibrated, smooth sensitivity (reduced for touch on mobile)
                const isMobile = (window.innerWidth || 800) < 768;
                const speedMultiplier = isMobile ? 0.16 : 0.24;

                this.sphericalDelta.theta -= 2 * Math.PI * deltaX / this.domElement.clientWidth * speedMultiplier;
                this.sphericalDelta.phi -= 2 * Math.PI * deltaY / this.domElement.clientHeight * speedMultiplier;

                this.previousMousePosition = { x: e.clientX, y: e.clientY };
            });

            window.addEventListener('pointerup', () => {
                this.isDragging = false;
            });

            // Touch-based Pinch to Zoom for Mobile (gentle and smooth)
            this.domElement.addEventListener('touchstart', (e) => {
                if (!this.enabled) return;
                if (e.touches.length === 2) {
                    this.isDragging = false;
                    this.touchStartDist = Math.hypot(
                        e.touches[0].clientX - e.touches[1].clientX,
                        e.touches[0].clientY - e.touches[1].clientY
                    );
                }
            }, { passive: true });

            this.domElement.addEventListener('touchmove', (e) => {
                if (!this.enabled) return;
                if (e.touches.length === 2 && this.touchStartDist > 0) {
                    const currentDist = Math.hypot(
                        e.touches[0].clientX - e.touches[1].clientX,
                        e.touches[0].clientY - e.touches[1].clientY
                    );
                    if (currentDist > 0) {
                        const distDelta = currentDist - this.touchStartDist;
                        // Controlled, smooth zoom without sudden jumps
                        const pinchFactor = 1 - (distDelta / 900);
                        this.scale *= Math.min(1.03, Math.max(0.97, pinchFactor));
                        this.touchStartDist = currentDist;
                    }
                }
            }, { passive: true });

            this.domElement.addEventListener('touchend', (e) => {
                if (e.touches.length < 2) {
                    this.touchStartDist = 0;
                }
            }, { passive: true });

            this.domElement.addEventListener('wheel', (e) => {
                if (!this.enabled) return;
                e.preventDefault();
                const zoomFactor = 1.04;
                if (e.deltaY < 0) {
                    this.scale /= zoomFactor;
                } else {
                    this.scale *= zoomFactor;
                }
            }, { passive: false });
        }

        update() {
            if (!this.enabled) return;

            this.spherical.theta += this.sphericalDelta.theta;
            this.spherical.phi += this.sphericalDelta.phi;

            // Restrict phi to avoid flipping upside-down
            this.spherical.phi = Math.max(0.15, Math.min(Math.PI / 2 + 0.05, this.spherical.phi));
            this.spherical.radius *= this.scale;
            this.spherical.radius = Math.max(this.minDistance, Math.min(this.maxDistance, this.spherical.radius));

            const offset = new THREE.Vector3().setFromSpherical(this.spherical);
            this.camera.position.copy(this.target).add(offset);
            this.camera.lookAt(this.target);

            if (this.enableDamping) {
                this.sphericalDelta.theta *= (1 - this.dampingFactor);
                this.sphericalDelta.phi *= (1 - this.dampingFactor);
            } else {
                this.sphericalDelta.set(0, 0, 0);
            }
            this.scale = 1;
        }
    }

    /**
     * Procedural Web Audio API Sound Synthesizer for Retro Gaming & High-Tech Cyber SFX
     */
    class RetroAudioFX {
        constructor() {
            this.ctx = null;
            this.isMuted = false;
        }

        initContext() {
            if (!this.ctx && (window.AudioContext || window.webkitAudioContext)) {
                const AudioCtx = window.AudioContext || window.webkitAudioContext;
                this.ctx = new AudioCtx();
            }
            if (this.ctx && this.ctx.state === 'suspended') {
                this.ctx.resume();
            }
        }

        playTargetLock() {
            if (this.isMuted) return;
            try {
                this.initContext();
                if (!this.ctx) return;
                const now = this.ctx.currentTime;

                // Retro high-tech dual beep arpeggio (scanner target acquisition)
                [660, 990].forEach((freq, idx) => {
                    const osc = this.ctx.createOscillator();
                    const gain = this.ctx.createGain();
                    osc.type = 'sine';
                    osc.frequency.setValueAtTime(freq, now + idx * 0.08);

                    gain.gain.setValueAtTime(0.09, now + idx * 0.08);
                    gain.gain.exponentialRampToValueAtTime(0.001, now + idx * 0.08 + 0.07);

                    osc.connect(gain);
                    gain.connect(this.ctx.destination);

                    osc.start(now + idx * 0.08);
                    osc.stop(now + idx * 0.08 + 0.08);
                });
            } catch (e) {
                console.warn('Audio FX error:', e);
            }
        }

        playComponentInstall() {
            if (this.isMuted) return;
            try {
                this.initContext();
                if (!this.ctx) return;
                const now = this.ctx.currentTime;

                // Cyberpunk mechanical snap + electric latch sweep
                const osc = this.ctx.createOscillator();
                const gain = this.ctx.createGain();

                osc.type = 'triangle';
                osc.frequency.setValueAtTime(220, now);
                osc.frequency.exponentialRampToValueAtTime(880, now + 0.12);
                osc.frequency.exponentialRampToValueAtTime(440, now + 0.25);

                gain.gain.setValueAtTime(0.14, now);
                gain.gain.exponentialRampToValueAtTime(0.001, now + 0.3);

                osc.connect(gain);
                gain.connect(this.ctx.destination);

                osc.start(now);
                osc.stop(now + 0.3);

                // Sub-bass click
                const subOsc = this.ctx.createOscillator();
                const subGain = this.ctx.createGain();
                subOsc.type = 'sine';
                subOsc.frequency.setValueAtTime(160, now);
                subOsc.frequency.exponentialRampToValueAtTime(40, now + 0.16);
                subGain.gain.setValueAtTime(0.22, now);
                subGain.gain.exponentialRampToValueAtTime(0.001, now + 0.16);
                subOsc.connect(subGain);
                subGain.connect(this.ctx.destination);
                subOsc.start(now);
                subOsc.stop(now + 0.16);
            } catch (e) {
                console.warn('Audio FX error:', e);
            }
        }

        playPowerSurgeFanfare() {
            if (this.isMuted) return;
            try {
                this.initContext();
                if (!this.ctx) return;
                const now = this.ctx.currentTime;

                // 8-bit / 16-bit victory arpeggio chord (C Major 9)
                const notes = [523.25, 659.25, 783.99, 987.77, 1046.50, 1318.51];
                notes.forEach((freq, idx) => {
                    const osc = this.ctx.createOscillator();
                    const gain = this.ctx.createGain();
                    osc.type = 'triangle';
                    osc.frequency.setValueAtTime(freq, now + idx * 0.07);

                    gain.gain.setValueAtTime(0.12, now + idx * 0.07);
                    gain.gain.exponentialRampToValueAtTime(0.001, now + idx * 0.07 + 0.45);

                    osc.connect(gain);
                    gain.connect(this.ctx.destination);

                    osc.start(now + idx * 0.07);
                    osc.stop(now + idx * 0.07 + 0.5);
                });
            } catch (e) {
                console.warn('Audio FX error:', e);
            }
        }

        toggleMute() {
            this.isMuted = !this.isMuted;
            return this.isMuted;
        }
    }

    class CaseStudio3D {
        constructor(containerId, options = {}) {
            this.container = document.getElementById(containerId);
            if (!this.container) {
                console.error('CaseStudio3D container not found:', containerId);
                return;
            }

            this.options = Object.assign({
                initialMode: 'studio',
                rgbTheme: 'cyberpunk',
                enableShadows: true,
                autoRotateSpeed: 0.8,
                onComponentSelect: null,
                onComponentHover: null
            }, options);

            this.currentMode = this.options.initialMode;
            this.rgbTheme = this.options.rgbTheme;
            this.explodeFactor = 0;
            this.tourStepIndex = 0;
            this.isPoweredOn = true;
            this.isGlassPanelOpen = false;
            this.autoRotate = false;
            this.activeSlot = null;
            this.isUpgradeSequenceRunning = false;

            this.audioFX = new RetroAudioFX();

            this.fanMeshes = [];
            this.rgbMaterials = [];
            this.hotspots = [];
            this.hotspotElements = {};
            this.components3D = {};
            this.slotData = {};

            this.tourSteps = [
                {
                    id: 'case',
                    title: 'PC Chassis',
                    subtitle: 'Dual-Chamber Mid-Tower Chassis',
                    desc: 'Dual-chamber tempered glass chassis with high-airflow front intake and 360mm radiator support.',
                    cameraPos: { x: 26, y: 14, z: 30 },
                    targetPos: { x: 0, y: 0, z: 0 },
                    slotSlug: 'case'
                },
                {
                    id: 'motherboard',
                    title: 'Motherboard',
                    subtitle: 'AM5 / LGA1700 Flagship PCB',
                    desc: 'Heavy-duty VRM heatsinks, reinforced PCIe Gen 5 armor, and integrated thermal shields.',
                    cameraPos: { x: 11.5, y: 2.8, z: 3.5 },
                    targetPos: { x: -3.2, y: 1.2, z: 0.0 },
                    slotSlug: 'motherboard'
                },
                {
                    id: 'cpu',
                    title: 'Processor (CPU)',
                    subtitle: 'Multi-Core Compute Engine',
                    desc: 'High-performance CPU seated beneath the socket bracket and integrated heatspreader.',
                    cameraPos: { x: 5.5, y: 4.2, z: 0.2 },
                    targetPos: { x: -3.2, y: 3.2, z: -1.8 },
                    slotSlug: 'cpu'
                },
                {
                    id: 'cpu-cooler',
                    title: 'Liquid Cooler (AIO)',
                    subtitle: '360mm Liquid AIO with RGB Pump Block',
                    desc: 'Triple 120mm PWM RGB radiator fans connected to a mirror-finish pump block.',
                    cameraPos: { x: 9.0, y: 7.8, z: 6.5 },
                    targetPos: { x: -1.5, y: 4.6, z: -0.5 },
                    slotSlug: 'cpu-cooler'
                },
                {
                    id: 'gpu',
                    title: 'Graphics Card (GPU)',
                    subtitle: 'High-TDP Triple-Fan Accelerator',
                    desc: 'Reinforced backplate, copper heatpipes, and triple axial fans seated in PCIe x16 slot.',
                    cameraPos: { x: 10.0, y: 1.8, z: 4.5 },
                    targetPos: { x: -0.6, y: 0.6, z: 0.5 },
                    slotSlug: 'gpu'
                },
                {
                    id: 'ram',
                    title: 'Memory (RAM)',
                    subtitle: 'Dual-Channel RGB DDR5 Modules',
                    desc: 'Low-latency memory sticks with diffused top RGB lightbars and brushed aluminum heatspreaders.',
                    cameraPos: { x: 4.5, y: 5.8, z: 3.8 },
                    targetPos: { x: -3.0, y: 3.8, z: 1.4 },
                    slotSlug: 'ram'
                },
                {
                    id: 'storage',
                    title: 'Storage (SSD/NVMe)',
                    subtitle: 'PCIe 4.0 / 5.0 High-Speed NVMe M.2',
                    desc: 'Ultra-fast M.2 solid-state storage seated under dedicated aluminum heatsinks.',
                    cameraPos: { x: 5.2, y: -0.4, z: 3.6 },
                    targetPos: { x: -3.0, y: -1.8, z: 1.2 },
                    slotSlug: 'storage'
                },
                {
                    id: 'power-supply',
                    title: 'Power Supply (PSU)',
                    subtitle: '80+ Gold Modular PSU',
                    desc: 'High-efficiency modular power delivery unit seated in lower isolated PSU chamber.',
                    cameraPos: { x: 11.0, y: -4.0, z: 1.0 },
                    targetPos: { x: 1.0, y: -5.6, z: -4.0 },
                    slotSlug: 'power-supply'
                }
            ];

            this.init();
        }

        init() {
            this.setupRenderer();
            this.setupCameraAndControls();
            this.setupLighting();
            this.buildProceduralRig();
            this.setupHotspots();
            this.setupRaycasting();
            this.bindEvents();
            this.playIntroEntrance();
            this.animate(0);
        }

        setupRenderer() {
            this.scene = new THREE.Scene();
            this.scene.background = new THREE.Color(0x070a11);
            this.scene.fog = new THREE.FogExp2(0x070a11, 0.012);

            const width = this.container.clientWidth || 800;
            const height = this.container.clientHeight || 640;

            this.renderer = new THREE.WebGLRenderer({
                antialias: true,
                alpha: true,
                powerPreference: 'high-performance'
            });
            this.renderer.setSize(width, height);
            this.renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
            this.renderer.shadowMap.enabled = this.options.enableShadows;
            this.renderer.shadowMap.type = THREE.PCFSoftShadowMap;

            this.container.appendChild(this.renderer.domElement);
        }

        setupCameraAndControls() {
            const width = this.container.clientWidth || window.innerWidth || 800;
            const height = this.container.clientHeight || window.innerHeight || 640;
            const aspect = width / height;
            const isMobile = width < 768;

            const initialFov = width < 600 ? 58 : (width < 992 ? 46 : 36);
            this.camera = new THREE.PerspectiveCamera(initialFov, aspect, 0.1, 200);

            // Initialize camera directly at the intro entrance start position to avoid any 1-frame visual jump
            const introStartPos = isMobile ? { x: 48, y: 28, z: 56 } : { x: 32, y: 18, z: 36 };
            this.camera.position.set(introStartPos.x, introStartPos.y, introStartPos.z);

            if (typeof THREE.OrbitControls === 'function') {
                this.controls = new THREE.OrbitControls(this.camera, this.renderer.domElement);
                this.controls.enableDamping = true;
                this.controls.dampingFactor = 0.08;
                this.controls.maxPolarAngle = Math.PI / 2 + 0.05;
                this.controls.minDistance = isMobile ? 8 : 5;
                this.controls.maxDistance = isMobile ? 55 : 32;
                this.controls.rotateSpeed = isMobile ? 0.25 : 0.45;
                this.controls.zoomSpeed = isMobile ? 0.4 : 0.7;
                this.controls.target.set(0, 0, 0);
            } else {
                this.controls = new SimpleOrbitControls(this.camera, this.renderer.domElement);
            }
        }

        setupLighting() {
            this.ambientLight = new THREE.AmbientLight(0xffffff, 1.0);
            this.scene.add(this.ambientLight);

            this.keyLight = new THREE.DirectionalLight(0xeef2ff, 2.6);
            this.keyLight.position.set(20, 30, 25);
            this.keyLight.castShadow = true;
            this.scene.add(this.keyLight);

            this.fillLight = new THREE.DirectionalLight(0x4060ff, 1.6);
            this.fillLight.position.set(-20, 15, -20);
            this.scene.add(this.fillLight);

            this.rimLight = new THREE.DirectionalLight(0xff4088, 1.8);
            this.rimLight.position.set(0, 20, -25);
            this.scene.add(this.rimLight);

            this.internalRgbLight = new THREE.PointLight(0x00f0ff, 4.2, 25);
            this.internalRgbLight.position.set(0, 2, 2);
            this.scene.add(this.internalRgbLight);

            this.internalRgbLight2 = new THREE.PointLight(0xff007f, 3.2, 20);
            this.internalRgbLight2.position.set(1, -2, 1);
            this.scene.add(this.internalRgbLight2);

            // Studio Floor
            const floorGeo = new THREE.PlaneGeometry(140, 140);
            const floorMat = new THREE.MeshStandardMaterial({
                color: 0x060910,
                roughness: 0.35,
                metalness: 0.8
            });
            const floor = new THREE.Mesh(floorGeo, floorMat);
            floor.rotation.x = -Math.PI / 2;
            floor.position.y = -8.05;
            floor.receiveShadow = true;
            this.scene.add(floor);

            const grid = new THREE.GridHelper(100, 50, 0x1f2b3e, 0x0f1725);
            grid.position.y = -8.0;
            this.scene.add(grid);

            // Pedestal Platform
            const pedGeo = new THREE.CylinderGeometry(14, 15, 0.4, 48);
            const pedMat = new THREE.MeshStandardMaterial({
                color: 0x0d121c,
                metalness: 0.9,
                roughness: 0.3
            });
            const ped = new THREE.Mesh(pedGeo, pedMat);
            ped.position.y = -7.85;
            ped.receiveShadow = true;
            this.scene.add(ped);

            const ringGeo = new THREE.RingGeometry(13.8, 14.2, 48);
            const ringMat = new THREE.MeshBasicMaterial({
                color: 0x00d2ff,
                side: THREE.DoubleSide
            });
            this.pedestalRing = new THREE.Mesh(ringGeo, ringMat);
            this.pedestalRing.rotation.x = Math.PI / 2;
            this.pedestalRing.position.y = -7.64;
            this.scene.add(this.pedestalRing);
            this.rgbMaterials.push(ringMat);
        }

        createRgbMaterial(colorHex = 0x00f0ff, intensity = 2.2) {
            const mat = new THREE.MeshStandardMaterial({
                color: colorHex,
                emissive: colorHex,
                emissiveIntensity: intensity,
                roughness: 0.2,
                metalness: 0.1
            });
            this.rgbMaterials.push(mat);
            return mat;
        }

        buildProceduralRig() {
            this.rigRoot = new THREE.Group();
            this.scene.add(this.rigRoot);

            this.caseGroup = new THREE.Group();
            this.glassGroup = new THREE.Group();
            this.moboGroup = new THREE.Group();
            this.cpuGroup = new THREE.Group();
            this.gpuGroup = new THREE.Group();
            this.coolerGroup = new THREE.Group();
            this.ramGroup = new THREE.Group();
            this.storageGroup = new THREE.Group();
            this.psuGroup = new THREE.Group();
            this.frontPanelGroup = new THREE.Group();

            this.rigRoot.add(this.caseGroup);
            this.rigRoot.add(this.glassGroup);
            this.rigRoot.add(this.moboGroup);
            this.rigRoot.add(this.cpuGroup);
            this.rigRoot.add(this.gpuGroup);
            this.rigRoot.add(this.coolerGroup);
            this.rigRoot.add(this.ramGroup);
            this.rigRoot.add(this.storageGroup);
            this.rigRoot.add(this.psuGroup);
            this.rigRoot.add(this.frontPanelGroup);

            this.buildCaseChassis();
            this.buildMotherboard();
            this.buildCpu();
            this.buildCpuCooler();
            this.buildGpu();
            this.buildRamAndStorage();
            this.buildPowerSupply();
            this.buildFans();

            this.rigRoot.position.set(0, 0, 0);
        }

        buildCaseChassis() {
            const metalMat = new THREE.MeshStandardMaterial({
                color: 0x161b26,
                metalness: 0.85,
                roughness: 0.35
            });

            // Bottom base
            const baseGeo = new THREE.BoxGeometry(8, 0.4, 16);
            const base = new THREE.Mesh(baseGeo, metalMat);
            base.position.set(0, -7.0, 0);
            base.receiveShadow = true;
            this.caseGroup.add(base);

            // 4 Rubber Feet
            const footGeo = new THREE.CylinderGeometry(0.5, 0.6, 0.6, 16);
            const footMat = new THREE.MeshStandardMaterial({ color: 0x05070a, roughness: 0.9 });
            [
                [-3.2, -7.4, 6.8],
                [3.2, -7.4, 6.8],
                [-3.2, -7.4, -6.8],
                [3.2, -7.4, -6.8]
            ].forEach(([x, y, z]) => {
                const foot = new THREE.Mesh(footGeo, footMat);
                foot.position.set(x, y, z);
                this.caseGroup.add(foot);
            });

            // Top Panel
            const topGeo = new THREE.BoxGeometry(8, 0.3, 16);
            const top = new THREE.Mesh(topGeo, metalMat);
            top.position.set(0, 7.0, 0);
            top.castShadow = true;
            this.caseGroup.add(top);

            // Back Panel with I/O shield cutout and PCIe slots
            const backGeo = new THREE.BoxGeometry(8, 14, 0.3);
            const back = new THREE.Mesh(backGeo, metalMat);
            back.position.set(0, 0, -8.0);
            back.castShadow = true;
            this.caseGroup.add(back);

            // Right Solid Steel Side Panel
            const rightGeo = new THREE.BoxGeometry(0.2, 14, 16);
            const rightPanel = new THREE.Mesh(rightGeo, metalMat);
            rightPanel.position.set(-4.0, 0, 0);
            rightPanel.castShadow = true;
            this.caseGroup.add(rightPanel);

            // Front Mesh Intake Panel
            const frontMeshMat = new THREE.MeshStandardMaterial({
                color: 0x1f293d,
                metalness: 0.9,
                roughness: 0.4,
                wireframe: false
            });
            const frontGeo = new THREE.BoxGeometry(7.8, 13.8, 0.4);
            const front = new THREE.Mesh(frontGeo, frontMeshMat);
            front.position.set(0, 0, 8.0);
            this.frontPanelGroup.add(front);

            // Left Tempered Glass Side Panel
            const glassMat = new THREE.MeshPhysicalMaterial({
                color: 0xffffff,
                transparent: true,
                opacity: 0.32,
                roughness: 0.05,
                metalness: 0.1,
                transmission: 0.85,
                ior: 1.5,
                reflectivity: 0.8,
                clearcoat: 1.0,
                clearcoatRoughness: 0.05
            });
            const glassGeo = new THREE.BoxGeometry(0.15, 13.8, 15.8);
            this.glassMesh = new THREE.Mesh(glassGeo, glassMat);
            this.glassMesh.position.set(4.0, 0, 0);
            this.glassMesh.castShadow = true;
            this.glassGroup.add(this.glassMesh);

            // PSU Shroud Shelf (Dual chamber partition)
            const shroudGeo = new THREE.BoxGeometry(7.8, 0.3, 15.6);
            const shroud = new THREE.Mesh(shroudGeo, metalMat);
            shroud.position.set(0, -4.2, 0);
            shroud.receiveShadow = true;
            this.caseGroup.add(shroud);

            this.components3D['case'] = this.caseGroup;
        }

        buildMotherboard() {
            const moboRoot = new THREE.Group();

            const pcbMat = new THREE.MeshStandardMaterial({
                color: 0x111622,
                roughness: 0.6,
                metalness: 0.3
            });
            const pcbGeo = new THREE.BoxGeometry(0.2, 10.5, 10.5);
            const pcb = new THREE.Mesh(pcbGeo, pcbMat);
            pcb.position.set(-3.5, 1.2, 0);
            pcb.castShadow = true;
            pcb.receiveShadow = true;
            moboRoot.add(pcb);

            // VRM Heatsinks
            const vrmMat = new THREE.MeshStandardMaterial({
                color: 0x242d40,
                metalness: 0.9,
                roughness: 0.2
            });
            const vrmTopGeo = new THREE.BoxGeometry(0.8, 1.4, 4.2);
            const vrmTop = new THREE.Mesh(vrmTopGeo, vrmMat);
            vrmTop.position.set(-3.1, 5.4, -1.8);
            moboRoot.add(vrmTop);

            const vrmLeftGeo = new THREE.BoxGeometry(0.8, 4.0, 1.4);
            const vrmLeft = new THREE.Mesh(vrmLeftGeo, vrmMat);
            vrmLeft.position.set(-3.1, 3.2, -4.2);
            moboRoot.add(vrmLeft);

            // Chipset Heatsink with RGB Logo
            const chipsetGeo = new THREE.BoxGeometry(0.6, 2.8, 3.2);
            const chipset = new THREE.Mesh(chipsetGeo, vrmMat);
            chipset.position.set(-3.1, -2.4, 2.6);
            moboRoot.add(chipset);

            const moboRgbGeo = new THREE.BoxGeometry(0.05, 0.4, 2.2);
            const moboRgbMat = this.createRgbMaterial(0x00f0ff, 2.2);
            const moboRgb = new THREE.Mesh(moboRgbGeo, moboRgbMat);
            moboRgb.position.set(-2.75, -2.4, 2.6);
            moboRoot.add(moboRgb);

            // PCIe Slots
            const pcieMat = new THREE.MeshStandardMaterial({ color: 0x0a0e17, metalness: 0.8, roughness: 0.4 });
            const pcieArmoredMat = new THREE.MeshStandardMaterial({ color: 0x94a3b8, metalness: 0.95, roughness: 0.15 });

            const pcie1Geo = new THREE.BoxGeometry(0.4, 0.4, 6.2);
            const pcie1 = new THREE.Mesh(pcie1Geo, pcieArmoredMat);
            pcie1.position.set(-3.2, 0.6, 0.5);
            moboRoot.add(pcie1);

            const pcie2Geo = new THREE.BoxGeometry(0.4, 0.35, 6.0);
            const pcie2 = new THREE.Mesh(pcie2Geo, pcieMat);
            pcie2.position.set(-3.2, -1.8, 0.5);
            moboRoot.add(pcie2);

            this.moboGroup.add(moboRoot);
            this.components3D['motherboard'] = this.moboGroup;
        }

        buildCpu() {
            const cpuRoot = new THREE.Group();

            // CPU Socket
            const socketGeo = new THREE.BoxGeometry(0.15, 2.8, 2.8);
            const socketMat = new THREE.MeshStandardMaterial({ color: 0x05070a, roughness: 0.8 });
            const socket = new THREE.Mesh(socketGeo, socketMat);
            socket.position.set(-3.35, 3.2, -1.8);
            cpuRoot.add(socket);

            // CPU IHS (Integrated Heat Spreader)
            const ihsGeo = new THREE.BoxGeometry(0.18, 2.2, 2.2);
            const ihsMat = new THREE.MeshStandardMaterial({ color: 0xd1d5db, metalness: 0.95, roughness: 0.15 });
            const ihs = new THREE.Mesh(ihsGeo, ihsMat);
            ihs.position.set(-3.25, 3.2, -1.8);
            cpuRoot.add(ihs);

            this.cpuGroup.add(cpuRoot);
            this.components3D['cpu'] = this.cpuGroup;
        }

        buildCpuCooler() {
            const coolerRoot = new THREE.Group();

            // 360mm Radiator on Top
            const radGeo = new THREE.BoxGeometry(6.4, 0.9, 13.5);
            const radMat = new THREE.MeshStandardMaterial({
                color: 0x181e2b,
                metalness: 0.85,
                roughness: 0.3
            });
            const rad = new THREE.Mesh(radGeo, radMat);
            rad.position.set(0, 6.4, 0);
            rad.castShadow = true;
            coolerRoot.add(rad);

            // 3 Radiator Fans with RGB rings
            for (let i = 0; i < 3; i++) {
                const zPos = -4.0 + i * 4.0;

                const fanHousingGeo = new THREE.BoxGeometry(4.0, 0.4, 3.8);
                const fanHousing = new THREE.Mesh(fanHousingGeo, radMat);
                fanHousing.position.set(0, 5.75, zPos);
                coolerRoot.add(fanHousing);

                const rgbRingGeo = new THREE.TorusGeometry(1.6, 0.18, 16, 32);
                const rgbRingMat = this.createRgbMaterial(0x00f0ff, 2.6);
                const rgbRing = new THREE.Mesh(rgbRingGeo, rgbRingMat);
                rgbRing.rotation.x = Math.PI / 2;
                rgbRing.position.set(0, 5.5, zPos);
                coolerRoot.add(rgbRing);

                const bladeGroup = new THREE.Group();
                bladeGroup.position.set(0, 5.5, zPos);
                const bladeGeo = new THREE.BoxGeometry(1.4, 0.05, 0.3);
                const bladeMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, roughness: 0.5 });
                for (let b = 0; b < 7; b++) {
                    const blade = new THREE.Mesh(bladeGeo, bladeMat);
                    blade.rotation.y = (b / 7) * Math.PI * 2;
                    bladeGroup.add(blade);
                }
                coolerRoot.add(bladeGroup);
                this.fanMeshes.push({ mesh: bladeGroup, axis: 'y', speed: 0.1 });
            }

            // CPU Pump Block (Circular Infinity Mirror)
            const pumpGeo = new THREE.CylinderGeometry(1.4, 1.4, 1.2, 32);
            const pumpMat = new THREE.MeshStandardMaterial({
                color: 0x111827,
                metalness: 0.9,
                roughness: 0.2
            });
            const pump = new THREE.Mesh(pumpGeo, pumpMat);
            pump.rotation.z = Math.PI / 2;
            pump.position.set(-2.7, 3.2, -1.8);
            coolerRoot.add(pump);

            const pumpRgbGeo = new THREE.RingGeometry(0.6, 1.2, 32);
            const pumpRgbMat = this.createRgbMaterial(0xff007f, 3.0);
            const pumpRgb = new THREE.Mesh(pumpRgbGeo, pumpRgbMat);
            pumpRgb.rotation.y = Math.PI / 2;
            pumpRgb.position.set(-2.05, 3.2, -1.8);
            coolerRoot.add(pumpRgb);

            // Sleeved Coolant Tubes (Braided curves)
            const curve1 = new THREE.CatmullRomCurve3([
                new THREE.Vector3(-2.2, 3.6, -1.5),
                new THREE.Vector3(-1.0, 4.8, -1.0),
                new THREE.Vector3(0.0, 5.6, -2.5)
            ]);
            const tube1Geo = new THREE.TubeGeometry(curve1, 24, 0.2, 12, false);
            const tubeMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, roughness: 0.7 });
            const tube1 = new THREE.Mesh(tube1Geo, tubeMat);
            coolerRoot.add(tube1);

            const curve2 = new THREE.CatmullRomCurve3([
                new THREE.Vector3(-2.2, 2.8, -1.5),
                new THREE.Vector3(-0.8, 4.2, -0.6),
                new THREE.Vector3(0.0, 5.6, -1.8)
            ]);
            const tube2Geo = new THREE.TubeGeometry(curve2, 24, 0.2, 12, false);
            const tube2 = new THREE.Mesh(tube2Geo, tubeMat);
            coolerRoot.add(tube2);

            this.coolerGroup.add(coolerRoot);
            this.components3D['cpu-cooler'] = this.coolerGroup;
        }

        buildGpu() {
            const gpuRoot = new THREE.Group();

            const shroudGeo = new THREE.BoxGeometry(2.4, 3.8, 12.5);
            const shroudMat = new THREE.MeshStandardMaterial({
                color: 0x1b1f2b,
                metalness: 0.9,
                roughness: 0.25
            });
            const shroud = new THREE.Mesh(shroudGeo, shroudMat);
            shroud.castShadow = true;
            shroud.receiveShadow = true;
            gpuRoot.add(shroud);

            const backplateGeo = new THREE.BoxGeometry(2.45, 0.1, 12.5);
            const backplateMat = new THREE.MeshStandardMaterial({
                color: 0x2d3446,
                metalness: 0.95,
                roughness: 0.2
            });
            const backplate = new THREE.Mesh(backplateGeo, backplateMat);
            backplate.position.set(0, 1.95, 0);
            gpuRoot.add(backplate);

            const sideRgbGeo = new THREE.BoxGeometry(0.1, 0.6, 6.0);
            const sideRgbMat = this.createRgbMaterial(0x00f0ff, 3.0);
            const sideRgb = new THREE.Mesh(sideRgbGeo, sideRgbMat);
            sideRgb.position.set(1.22, 1.2, 0.5);
            gpuRoot.add(sideRgb);

            const finGeo = new THREE.BoxGeometry(0.1, 1.8, 8.5);
            const finMat = new THREE.MeshStandardMaterial({ color: 0x94a3b8, metalness: 0.9, roughness: 0.3 });
            const fins = new THREE.Mesh(finGeo, finMat);
            fins.position.set(1.22, -0.6, 0.5);
            gpuRoot.add(fins);

            for (let i = 0; i < 3; i++) {
                const zOffset = -3.6 + i * 3.6;
                const ringGeo = new THREE.TorusGeometry(1.4, 0.15, 16, 32);
                const ringMat = new THREE.MeshStandardMaterial({ color: 0x0f172a, metalness: 0.8, roughness: 0.3 });
                const ring = new THREE.Mesh(ringGeo, ringMat);
                ring.rotation.y = Math.PI / 2;
                ring.position.set(1.23, -0.6, zOffset);
                gpuRoot.add(ring);

                const bladeGroup = new THREE.Group();
                bladeGroup.position.set(1.23, -0.6, zOffset);
                const bladeGeo = new THREE.BoxGeometry(0.05, 0.1, 1.2);
                const bladeMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, roughness: 0.4 });
                for (let b = 0; b < 9; b++) {
                    const bMesh = new THREE.Mesh(bladeGeo, bladeMat);
                    bMesh.rotation.x = (b / 9) * Math.PI * 2;
                    bladeGroup.add(bMesh);
                }
                gpuRoot.add(bladeGroup);
                this.fanMeshes.push({ mesh: bladeGroup, axis: 'x', speed: 0.12 });
            }

            const bracketGeo = new THREE.BoxGeometry(0.8, 4.8, 0.3);
            const bracketMat = new THREE.MeshStandardMaterial({ color: 0x94a3b8, metalness: 0.95, roughness: 0.15 });
            const bracket = new THREE.Mesh(bracketGeo, bracketMat);
            bracket.position.set(0.6, 0.2, -6.35);
            gpuRoot.add(bracket);

            gpuRoot.position.set(-1.8, 0.6, 0.5);
            this.gpuGroup.add(gpuRoot);
            this.components3D['gpu'] = this.gpuGroup;
        }

        buildRamAndStorage() {
            const ramRoot = new THREE.Group();
            const ramMat = new THREE.MeshStandardMaterial({
                color: 0x222736,
                metalness: 0.8,
                roughness: 0.3
            });
            const ramRgbMat = this.createRgbMaterial(0xff007f, 2.5);

            for (let i = 0; i < 2; i++) {
                const zPos = 1.0 + i * 0.8;

                const spreaderGeo = new THREE.BoxGeometry(0.3, 1.8, 2.8);
                const spreader = new THREE.Mesh(spreaderGeo, ramMat);
                spreader.position.set(-3.2, 3.4, zPos);
                spreader.castShadow = true;
                ramRoot.add(spreader);

                const rgbGeo = new THREE.BoxGeometry(0.32, 0.3, 2.85);
                const rgbBar = new THREE.Mesh(rgbGeo, ramRgbMat);
                rgbBar.position.set(-3.2, 4.35, zPos);
                ramRoot.add(rgbBar);
            }
            this.ramGroup.add(ramRoot);
            this.components3D['ram'] = this.ramGroup;

            const storageRoot = new THREE.Group();
            const nvmeGeo = new THREE.BoxGeometry(0.4, 0.3, 2.2);
            const nvmeMat = new THREE.MeshStandardMaterial({ color: 0x475569, metalness: 0.9, roughness: 0.2 });
            const nvme = new THREE.Mesh(nvmeGeo, nvmeMat);
            nvme.position.set(-3.2, -1.8, 1.2);
            storageRoot.add(nvme);
            this.storageGroup.add(storageRoot);
            this.components3D['storage'] = this.storageGroup;
        }

        buildPowerSupply() {
            const psuRoot = new THREE.Group();

            const psuGeo = new THREE.BoxGeometry(7.0, 2.6, 6.0);
            const psuMat = new THREE.MeshStandardMaterial({
                color: 0x131720,
                metalness: 0.85,
                roughness: 0.4
            });
            const psu = new THREE.Mesh(psuGeo, psuMat);
            psu.position.set(-0.8, -5.6, -4.5);
            psu.castShadow = true;
            psuRoot.add(psu);

            const badgeGeo = new THREE.BoxGeometry(0.1, 1.2, 2.6);
            const badgeMat = new THREE.MeshStandardMaterial({ color: 0xf59e0b, metalness: 0.9, roughness: 0.2 });
            const badge = new THREE.Mesh(badgeGeo, badgeMat);
            badge.position.set(2.72, -5.6, -4.5);
            psuRoot.add(badge);

            this.psuGroup.add(psuRoot);
            this.components3D['power-supply'] = this.psuGroup;
        }

        buildFans() {
            for (let i = 0; i < 2; i++) {
                const yPos = 1.8 - i * 4.2;
                const fanRingGeo = new THREE.TorusGeometry(1.8, 0.25, 16, 32);
                const fanRgbMat = this.createRgbMaterial(0x00f0ff, 2.4);
                const fanRing = new THREE.Mesh(fanRingGeo, fanRgbMat);
                fanRing.position.set(0, yPos, 8.2);
                this.frontPanelGroup.add(fanRing);

                const bladeGroup = new THREE.Group();
                bladeGroup.position.set(0, yPos, 8.2);
                const bladeGeo = new THREE.BoxGeometry(1.6, 0.1, 0.05);
                const bladeMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, roughness: 0.5 });
                for (let b = 0; b < 7; b++) {
                    const blade = new THREE.Mesh(bladeGeo, bladeMat);
                    blade.rotation.z = (b / 7) * Math.PI * 2;
                    bladeGroup.add(blade);
                }
                this.frontPanelGroup.add(bladeGroup);
                this.fanMeshes.push({ mesh: bladeGroup, axis: 'z', speed: 0.09 });
            }

            const rearFanRingGeo = new THREE.TorusGeometry(1.5, 0.22, 16, 32);
            const rearRgbMat = this.createRgbMaterial(0xff007f, 2.2);
            const rearFanRing = new THREE.Mesh(rearFanRingGeo, rearRgbMat);
            rearFanRing.position.set(0, 3.4, -8.2);
            this.caseGroup.add(rearFanRing);

            const rearBladeGroup = new THREE.Group();
            rearBladeGroup.position.set(0, 3.4, -8.2);
            const rBladeGeo = new THREE.BoxGeometry(1.3, 0.1, 0.05);
            const rBladeMat = new THREE.MeshStandardMaterial({ color: 0x1e293b, roughness: 0.5 });
            for (let b = 0; b < 7; b++) {
                const blade = new THREE.Mesh(rBladeGeo, rBladeMat);
                blade.rotation.z = (b / 7) * Math.PI * 2;
                rearBladeGroup.add(blade);
            }
            this.caseGroup.add(rearBladeGroup);
            this.fanMeshes.push({ mesh: rearBladeGroup, axis: 'z', speed: 0.1 });
        }

        setupHotspots() {
            this.hotspots = [
                { id: 'hotspot-case', title: 'Chassis', slug: 'case', worldPos: new THREE.Vector3(5.5, 4.5, 7.5), icon: 'bi-box' },
                { id: 'hotspot-cpu-cooler', title: 'AIO Cooler', slug: 'cpu-cooler', worldPos: new THREE.Vector3(0, 6.2, 0), icon: 'bi-snow' },
                { id: 'hotspot-cpu', title: 'CPU', slug: 'cpu', worldPos: new THREE.Vector3(-2.8, 3.2, -1.8), icon: 'bi-cpu' },
                { id: 'hotspot-motherboard', title: 'Motherboard', slug: 'motherboard', worldPos: new THREE.Vector3(-2.8, 1.8, -4.2), icon: 'bi-diagram-3' },
                { id: 'hotspot-ram', title: 'RAM Memory', slug: 'ram', worldPos: new THREE.Vector3(-2.8, 4.4, 1.4), icon: 'bi-memory' },
                { id: 'hotspot-storage', title: 'M.2 Storage', slug: 'storage', worldPos: new THREE.Vector3(-2.8, -1.8, 1.2), icon: 'bi-hdd-network' },
                { id: 'hotspot-gpu', title: 'GPU', slug: 'gpu', worldPos: new THREE.Vector3(0.5, 0.6, 2.0), icon: 'bi-display' },
                { id: 'hotspot-psu', title: 'Power Supply', slug: 'power-supply', worldPos: new THREE.Vector3(2.5, -5.6, -4.5), icon: 'bi-lightning-charge' }
            ];

            const hotspotLayer = document.getElementById('studioHotspotLayer');
            if (!hotspotLayer) return;

            hotspotLayer.innerHTML = '';
            this.hotspots.forEach(hp => {
                const el = document.createElement('button');
                el.type = 'button';
                el.className = 'studio-hotspot-pin';
                el.id = hp.id;
                el.setAttribute('data-slug', hp.slug);
                el.innerHTML = this.renderHotspotInner(hp);
                el.addEventListener('click', (e) => {
                    e.stopPropagation();
                    this.focusComponent(hp.slug);
                });
                hotspotLayer.appendChild(el);
                this.hotspotElements[hp.id] = el;
            });
        }

        renderHotspotInner(hp) {
            const data = this.slotData[hp.slug];
            const hasComp = data && data.hasComponent;

            if (hasComp) {
                const shortName = data.modelName ? (data.modelName.length > 18 ? data.modelName.substring(0, 16) + '…' : data.modelName) : hp.title;
                return `
                    <span class="pin-status-dot active"></span>
                    <span class="pin-icon"><i class="bi ${hp.icon}"></i></span>
                    <div class="pin-text-col">
                        <span class="pin-label">${hp.title}</span>
                        <span class="pin-detail">${shortName} &bull; $${data.price.toFixed(0)}</span>
                    </div>
                `;
            } else {
                return `
                    <span class="pin-status-dot empty"></span>
                    <span class="pin-icon"><i class="bi ${hp.icon}"></i></span>
                    <div class="pin-text-col">
                        <span class="pin-label">${hp.title}</span>
                        <span class="pin-detail empty-detail">+ Choose Part</span>
                    </div>
                `;
            }
        }

        updateSlotData(slotDataMap) {
            this.slotData = slotDataMap || {};
            this.hotspots.forEach(hp => {
                const el = this.hotspotElements[hp.id];
                if (el) {
                    el.innerHTML = this.renderHotspotInner(hp);
                    const hasComp = this.slotData[hp.slug] && this.slotData[hp.slug].hasComponent;
                    el.classList.toggle('has-part', !!hasComp);
                    el.classList.toggle('is-empty', !hasComp);
                }
            });
        }

        setupRaycasting() {
            this.raycaster = new THREE.Raycaster();
            this.mouse = new THREE.Vector2();
            let isDragging = false;
            let downX = 0, downY = 0;

            this.renderer.domElement.addEventListener('pointerdown', (e) => {
                downX = e.clientX;
                downY = e.clientY;
                isDragging = false;
            });

            this.renderer.domElement.addEventListener('pointermove', (e) => {
                if (Math.abs(e.clientX - downX) > 5 || Math.abs(e.clientY - downY) > 5) {
                    isDragging = true;
                }
            });

            this.renderer.domElement.addEventListener('pointerup', (e) => {
                if (isDragging) return;
                const rect = this.renderer.domElement.getBoundingClientRect();
                this.mouse.x = ((e.clientX - rect.left) / rect.width) * 2 - 1;
                this.mouse.y = -((e.clientY - rect.top) / rect.height) * 2 + 1;

                this.raycaster.setFromCamera(this.mouse, this.camera);
                const pickableObjects = [];
                Object.keys(this.components3D).forEach(slug => {
                    const grp = this.components3D[slug];
                    if (grp) {
                        grp.traverse(child => {
                            if (child.isMesh && child !== this.glassMesh) {
                                child.userData.slotSlug = slug;
                                pickableObjects.push(child);
                            }
                        });
                    }
                });

                const intersects = this.raycaster.intersectObjects(pickableObjects, false);
                if (intersects.length > 0) {
                    const hit = intersects[0];
                    const slotSlug = hit.object.userData.slotSlug;
                    if (slotSlug) {
                        this.focusComponent(slotSlug);
                    }
                }
            });
        }

        updateHotspots() {
            if (this.currentMode !== 'studio') {
                Object.values(this.hotspotElements).forEach(el => el.style.display = 'none');
                return;
            }

            const width = this.container.clientWidth || 800;
            const height = this.container.clientHeight || 640;
            const tempV = new THREE.Vector3();

            this.hotspots.forEach(hp => {
                const el = this.hotspotElements[hp.id];
                if (!el) return;

                tempV.copy(hp.worldPos);
                if (this.explodeFactor > 0 && this.components3D[hp.slug]) {
                    tempV.add(this.components3D[hp.slug].position);
                }

                tempV.project(this.camera);

                if (tempV.z > 1) {
                    el.style.display = 'none';
                    return;
                }

                const x = (tempV.x * 0.5 + 0.5) * width;
                const y = (-(tempV.y * 0.5) + 0.5) * height;

                el.style.display = 'flex';
                el.style.transform = `translate3d(${x}px, ${y}px, 0)`;
            });
        }

        getDefaultCameraPos() {
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            return isMobile ? { x: 38, y: 22, z: 46 } : { x: 21, y: 11, z: 24 };
        }

        getComponentFocusAngle(slug) {
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            if (isMobile) {
                const mobileAngles = {
                    'motherboard': { cameraPos: { x: 25, y: 10, z: 18 }, targetPos: { x: -2.0, y: 1.0, z: 0.0 } },
                    'cpu': { cameraPos: { x: 23, y: 12, z: 16 }, targetPos: { x: -2.5, y: 2.5, z: -1.0 } },
                    'gpu': { cameraPos: { x: 26, y: 9, z: 20 }, targetPos: { x: -0.5, y: 0.5, z: 0.5 } },
                    'ram': { cameraPos: { x: 24, y: 14, z: 18 }, targetPos: { x: -2.0, y: 3.0, z: 1.0 } },
                    'cpu-cooler': { cameraPos: { x: 26, y: 16, z: 22 }, targetPos: { x: -1.0, y: 3.5, z: -0.5 } },
                    'storage': { cameraPos: { x: 24, y: 6, z: 18 }, targetPos: { x: -2.0, y: -1.0, z: 1.0 } },
                    'power-supply': { cameraPos: { x: 28, y: 4, z: 16 }, targetPos: { x: 1.0, y: -4.0, z: -2.0 } },
                    'case': { cameraPos: { x: 38, y: 22, z: 46 }, targetPos: { x: 0, y: 0, z: 0 } }
                };
                return mobileAngles[slug] || { cameraPos: { x: 38, y: 22, z: 46 }, targetPos: { x: 0, y: 0, z: 0 } };
            }

            // Desktop (PC) zoomed in closer for sharp, immersive hardware inspection
            const desktopAngles = {
                'motherboard': { cameraPos: { x: 9.5, y: 2.2, z: 2.8 }, targetPos: { x: -3.2, y: 1.2, z: 0.0 } },
                'cpu': { cameraPos: { x: 4.8, y: 3.5, z: 0.2 }, targetPos: { x: -3.2, y: 3.2, z: -1.8 } },
                'gpu': { cameraPos: { x: 8.5, y: 1.4, z: 3.8 }, targetPos: { x: -0.6, y: 0.6, z: 0.5 } },
                'ram': { cameraPos: { x: 3.8, y: 4.8, z: 3.0 }, targetPos: { x: -3.0, y: 3.8, z: 1.4 } },
                'cpu-cooler': { cameraPos: { x: 7.5, y: 6.5, z: 5.2 }, targetPos: { x: -1.5, y: 4.6, z: -0.5 } },
                'storage': { cameraPos: { x: 4.2, y: -0.3, z: 2.8 }, targetPos: { x: -3.0, y: -1.8, z: 1.2 } },
                'power-supply': { cameraPos: { x: 9.2, y: -3.4, z: 0.8 }, targetPos: { x: 1.0, y: -5.6, z: -4.0 } },
                'case': { cameraPos: { x: 21, y: 11, z: 24 }, targetPos: { x: 0, y: 0, z: 0 } }
            };
            return desktopAngles[slug] || { cameraPos: { x: 21, y: 11, z: 24 }, targetPos: { x: 0, y: 0, z: 0 } };
        }

        playIntroEntrance() {
            if (this.controls) this.controls.enabled = false;
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            const startPos = isMobile ? { x: 48, y: 28, z: 56 } : { x: 32, y: 18, z: 36 };
            const endPos = this.getDefaultCameraPos();

            // Set without snapping
            this.camera.position.set(startPos.x, startPos.y, startPos.z);
            this.camera.lookAt(0, 0, 0);
            if (this.controls && this.controls.target) this.controls.target.set(0, 0, 0);
            if (this.controls && this.controls.updateSphericalFromCamera) this.controls.updateSphericalFromCamera();

            if (typeof gsap !== 'undefined') {
                gsap.to(this.camera.position, {
                    x: endPos.x,
                    y: endPos.y,
                    z: endPos.z,
                    duration: 1.8,
                    ease: 'power3.out',
                    onUpdate: () => {
                        this.camera.lookAt(0, 0, 0);
                        if (this.controls && this.controls.updateSphericalFromCamera) this.controls.updateSphericalFromCamera();
                    },
                    onComplete: () => {
                        if (this.controls) this.controls.enabled = true;
                    }
                });
            } else {
                this.camera.position.set(endPos.x, endPos.y, endPos.z);
                if (this.controls) this.controls.enabled = true;
            }
        }

        focusComponent(slug) {
            this.activeSlot = slug;
            const angle = this.getComponentFocusAngle(slug);
            this.animateCameraTo(angle.cameraPos, angle.targetPos, 1.2);

            if (this.options.onComponentSelect) {
                this.options.onComponentSelect(slug);
            }

            Object.keys(this.hotspotElements).forEach(id => {
                const el = this.hotspotElements[id];
                el.classList.toggle('active', id === `hotspot-${slug}`);
            });
        }

        animateCameraTo(targetPos, lookAtPos, duration = 1.1, onComplete = null) {
            if (this.controls) this.controls.enabled = false;

            if (typeof gsap !== 'undefined') {
                const tl = gsap.timeline({
                    onUpdate: () => {
                        this.camera.lookAt(lookAtPos.x, lookAtPos.y, lookAtPos.z);
                        if (this.controls && this.controls.updateSphericalFromCamera) {
                            this.controls.updateSphericalFromCamera();
                        }
                    },
                    onComplete: () => {
                        this.camera.lookAt(lookAtPos.x, lookAtPos.y, lookAtPos.z);
                        if (this.controls) {
                            if (this.controls.target) this.controls.target.set(lookAtPos.x, lookAtPos.y, lookAtPos.z);
                            if (this.controls.updateSphericalFromCamera) this.controls.updateSphericalFromCamera();
                            if (!this.isUpgradeSequenceRunning) this.controls.enabled = true;
                        }
                        if (onComplete) onComplete();
                    }
                });

                tl.to(this.camera.position, {
                    x: targetPos.x,
                    y: targetPos.y,
                    z: targetPos.z,
                    duration: duration,
                    ease: 'power2.inOut'
                }, 0);

                if (this.controls && this.controls.target) {
                    tl.to(this.controls.target, {
                        x: lookAtPos.x,
                        y: lookAtPos.y,
                        z: lookAtPos.z,
                        duration: duration,
                        ease: 'power2.inOut'
                    }, 0);
                }
            } else {
                this.camera.position.set(targetPos.x, targetPos.y, targetPos.z);
                if (this.controls && this.controls.target) {
                    this.controls.target.set(lookAtPos.x, lookAtPos.y, lookAtPos.z);
                    if (this.controls.updateSphericalFromCamera) this.controls.updateSphericalFromCamera();
                    if (!this.isUpgradeSequenceRunning) this.controls.enabled = true;
                }
                this.camera.lookAt(lookAtPos.x, lookAtPos.y, lookAtPos.z);
                if (onComplete) onComplete();
            }
        }

        setMode(mode) {
            this.currentMode = mode;
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            const studioPos = isMobile ? { x: 38, y: 22, z: 46 } : { x: 21, y: 11, z: 24 };
            const explodePos = isMobile ? { x: 34, y: 20, z: 42 } : { x: 19, y: 9.5, z: 21 };

            if (mode === 'studio') {
                this.setExplodeFactor(0);
                this.animateCameraTo(studioPos, { x: 0, y: 0, z: 0 }, 1.2);
            } else if (mode === 'explode') {
                this.setExplodeFactor(0.8);
                this.animateCameraTo(explodePos, { x: 0, y: 0, z: 0 }, 1.2);
            }
        }

        toggleExplode() {
            const nextFactor = this.explodeFactor > 0 ? 0 : 0.8;
            this.setExplodeFactor(nextFactor);
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            const studioPos = isMobile ? { x: 38, y: 22, z: 46 } : { x: 21, y: 11, z: 24 };
            const explodePos = isMobile ? { x: 34, y: 20, z: 42 } : { x: 19, y: 9.5, z: 21 };
            if (nextFactor > 0) {
                this.animateCameraTo(explodePos, { x: 0, y: 0, z: 0 }, 1.0);
            } else {
                this.animateCameraTo(studioPos, { x: 0, y: 0, z: 0 }, 1.0);
            }
            return nextFactor > 0;
        }

        setExplodeFactor(factor) {
            this.explodeFactor = Math.max(0, Math.min(1, factor));

            if (typeof gsap !== 'undefined') {
                gsap.to(this.glassGroup.position, { x: this.explodeFactor * 10, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.gpuGroup.position, { x: this.explodeFactor * 7, y: -this.explodeFactor * 1.5, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.coolerGroup.position, { y: this.explodeFactor * 6.5, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.frontPanelGroup.position, { z: this.explodeFactor * 6, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.ramGroup.position, { x: this.explodeFactor * 3.5, y: this.explodeFactor * 2.0, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.storageGroup.position, { x: this.explodeFactor * 3.5, duration: 0.6, ease: 'power2.out' });
                gsap.to(this.psuGroup.position, { x: this.explodeFactor * 4.5, duration: 0.6, ease: 'power2.out' });
            } else {
                this.glassGroup.position.x = this.explodeFactor * 10;
                this.gpuGroup.position.x = this.explodeFactor * 7;
                this.coolerGroup.position.y = this.explodeFactor * 6.5;
                this.frontPanelGroup.position.z = this.explodeFactor * 6;
                this.ramGroup.position.x = this.explodeFactor * 3.5;
                this.storageGroup.position.x = this.explodeFactor * 3.5;
                this.psuGroup.position.x = this.explodeFactor * 4.5;
            }
        }

        setRgbTheme(themeName) {
            this.rgbTheme = themeName;
            let color1 = 0x00f0ff;
            let color2 = 0xff007f;

            switch (themeName) {
                case 'cyberpunk':
                    color1 = 0x00f0ff;
                    color2 = 0xff007f;
                    break;
                case 'arctic':
                    color1 = 0xf8fafc;
                    color2 = 0x38bdf8;
                    break;
                case 'emerald':
                    color1 = 0x10b981;
                    color2 = 0x064e3b;
                    break;
                case 'sunset':
                    color1 = 0xf59e0b;
                    color2 = 0xec4899;
                    break;
                case 'matrix':
                    color1 = 0x22c55e;
                    color2 = 0x15803d;
                    break;
                case 'stealth':
                    color1 = 0x334155;
                    color2 = 0x1e293b;
                    break;
            }

            this.internalRgbLight.color.setHex(color1);
            this.internalRgbLight2.color.setHex(color2);

            this.rgbMaterials.forEach((mat, idx) => {
                const col = idx % 2 === 0 ? color1 : color2;
                mat.color.setHex(col);
                if (mat.emissive) mat.emissive.setHex(col);
            });
        }

        toggleGlassPanel() {
            this.isGlassPanelOpen = !this.isGlassPanelOpen;
            if (this.isGlassPanelOpen) {
                // 2-stage animation: pull out of chassis frame, then slide aside and rotate to not block interior view
                if (typeof gsap !== 'undefined') {
                    const tl = gsap.timeline();
                    tl.to(this.glassGroup.position, { x: 5.0, duration: 0.35, ease: 'power1.out' })
                      .to(this.glassGroup.position, { x: 15.0, z: -16.0, duration: 0.55, ease: 'power2.inOut' }, '-=0.05')
                      .to(this.glassGroup.rotation, { y: -Math.PI / 4, duration: 0.55, ease: 'power2.inOut' }, '<');
                } else {
                    this.glassGroup.position.set(15.0, 0, -16.0);
                    this.glassGroup.rotation.y = -Math.PI / 4;
                }
            } else {
                // Reverse animation: return from side back into chassis
                if (typeof gsap !== 'undefined') {
                    const tl = gsap.timeline();
                    tl.to(this.glassGroup.rotation, { y: 0, duration: 0.5, ease: 'power2.inOut' })
                      .to(this.glassGroup.position, { x: 5.0, z: 0.0, duration: 0.5, ease: 'power2.inOut' }, '<')
                      .to(this.glassGroup.position, { x: 0.0, duration: 0.35, ease: 'power1.out' });
                } else {
                    this.glassGroup.position.set(0, 0, 0);
                    this.glassGroup.rotation.y = 0;
                }
            }
            return this.isGlassPanelOpen;
        }

        toggleAutoRotate() {
            this.autoRotate = !this.autoRotate;
            return this.autoRotate;
        }

        resetCamera() {
            this.activeSlot = null;
            Object.keys(this.hotspotElements).forEach(id => {
                this.hotspotElements[id].classList.remove('active');
            });
            const isMobile = (this.container ? this.container.clientWidth : window.innerWidth) < 768;
            const resetPos = isMobile ? { x: 35, y: 18, z: 40 } : { x: 26, y: 14, z: 30 };
            this.animateCameraTo(resetPos, { x: 0, y: 0, z: 0 }, 1.2);
        }

        normalizeSlug(slugOrType) {
            if (!slugOrType) return 'gpu';
            let s = slugOrType.toString().toLowerCase().replace(/_/g, '-').trim();
            if (s === 'powersupply' || s === 'psu') s = 'power-supply';
            if (s === 'cpucooler' || s === 'cooler') s = 'cpu-cooler';
            if (s === 'memory') s = 'ram';
            return s;
        }

        animateComponentInstall(slug) {
            const normalized = this.normalizeSlug(slug);
            const group = this.components3D[normalized];
            if (!group) return;

            // Pulse internal lighting
            if (this.internalRgbLight && this.internalRgbLight2) {
                const origInt1 = this.internalRgbLight.intensity;
                const origInt2 = this.internalRgbLight2.intensity;
                if (typeof gsap !== 'undefined') {
                    gsap.to(this.internalRgbLight, { intensity: 7.5, duration: 0.22, yoyo: true, repeat: 1, ease: 'power1.inOut' });
                    gsap.to(this.internalRgbLight2, { intensity: 6.5, duration: 0.22, yoyo: true, repeat: 1, ease: 'power1.inOut' });
                }
            }

            // Mechanical snap animation based on component slot
            if (typeof gsap !== 'undefined') {
                const initialY = group.position.y;
                const initialX = group.position.x;
                const initialZ = group.position.z;

                if (normalized === 'gpu') {
                    // Drop into PCIe slot from top with satisfying bounce
                    group.position.y = initialY + 1.2;
                    gsap.to(group.position, {
                        y: initialY,
                        duration: 0.5,
                        ease: 'bounce.out'
                    });
                } else if (normalized === 'ram') {
                    // Slide into memory slot
                    group.position.y = initialY + 1.0;
                    gsap.to(group.position, {
                        y: initialY,
                        duration: 0.45,
                        ease: 'back.out(2)'
                    });
                } else if (normalized === 'cpu') {
                    // Seating snap with punch
                    group.scale.set(1.4, 1.4, 1.4);
                    gsap.to(group.scale, {
                        x: 1.0,
                        y: 1.0,
                        z: 1.0,
                        duration: 0.5,
                        ease: 'elastic.out(1, 0.5)'
                    });
                } else if (normalized === 'motherboard') {
                    // Mount to backplate
                    group.position.x = initialX - 0.8;
                    gsap.to(group.position, {
                        x: initialX,
                        duration: 0.5,
                        ease: 'power3.out'
                    });
                } else if (normalized === 'cpu-cooler') {
                    // Mount cooler pump down
                    group.position.y = initialY + 1.4;
                    gsap.to(group.position, {
                        y: initialY,
                        duration: 0.55,
                        ease: 'power2.out'
                    });
                } else if (normalized === 'power-supply') {
                    // Slide into PSU basement
                    group.position.z = initialZ - 2.0;
                    gsap.to(group.position, {
                        z: initialZ,
                        duration: 0.5,
                        ease: 'power2.out'
                    });
                } else if (normalized === 'storage') {
                    // NVMe snap
                    group.position.x = initialX + 0.6;
                    gsap.to(group.position, {
                        x: initialX,
                        duration: 0.4,
                        ease: 'back.out(1.5)'
                    });
                } else {
                    // Default scale pop
                    group.scale.set(1.2, 1.2, 1.2);
                    gsap.to(group.scale, {
                        x: 1.0,
                        y: 1.0,
                        z: 1.0,
                        duration: 0.45,
                        ease: 'power2.out'
                    });
                }

                // Emissive flash on all meshes inside the group
                group.traverse(child => {
                    if (child.isMesh && child.material) {
                        const mat = child.material;
                        if (mat.emissive) {
                            const originalEmissive = mat.emissive.getHex();
                            const originalIntensity = mat.emissiveIntensity !== undefined ? mat.emissiveIntensity : 0;
                            mat.emissive.setHex(0x00f0ff);
                            mat.emissiveIntensity = 3.5;
                            gsap.to(mat, {
                                emissiveIntensity: originalIntensity,
                                duration: 0.75,
                                ease: 'power2.out',
                                onComplete: () => {
                                    mat.emissive.setHex(originalEmissive);
                                }
                            });
                        }
                    }
                });
            }
        }

        triggerPowerSurge() {
            if (typeof gsap === 'undefined') return;

            const origLight1 = this.internalRgbLight ? this.internalRgbLight.intensity : 4.2;
            const origLight2 = this.internalRgbLight2 ? this.internalRgbLight2.intensity : 3.2;

            if (this.internalRgbLight && this.internalRgbLight2) {
                gsap.timeline()
                    .to(this.internalRgbLight, { intensity: 10.0, duration: 0.22, ease: 'power2.out' })
                    .to(this.internalRgbLight2, { intensity: 9.0, duration: 0.22, ease: 'power2.out' }, '<')
                    .to([this.internalRgbLight, this.internalRgbLight2], {
                        intensity: (i) => i === 0 ? origLight1 : origLight2,
                        duration: 0.9,
                        ease: 'power3.out'
                    });
            }

            // Speed up fan spin temporarily
            this.fanMeshes.forEach(fan => {
                const origSpeed = fan.speed;
                gsap.to(fan, {
                    speed: origSpeed * 3.5,
                    duration: 0.4,
                    yoyo: true,
                    repeat: 1,
                    ease: 'power1.inOut',
                    onComplete: () => { fan.speed = origSpeed; }
                });
            });
        }

        playUpgradeSequence(changes, callbacks = {}) {
            if (!changes || !changes.length) {
                if (callbacks.onComplete) callbacks.onComplete(false);
                return { skip: () => {} };
            }

            if (this.controls) this.controls.enabled = false;
            this.isUpgradeSequenceRunning = true;
            this.audioFX.initContext();

            // 1. Reset auto-rotate and smoothly orient the rig to standard 0 rotation so camera aligns perfectly
            this.autoRotate = false;
            if (typeof gsap !== 'undefined') {
                gsap.to(this.rigRoot.rotation, { x: 0, y: 0, z: 0, duration: 0.6, ease: 'power2.out' });
            } else {
                this.rigRoot.rotation.set(0, 0, 0);
            }

            // 2. Open side glass panel for crystal clear unobstructed visibility of the interior
            const wasGlassInitiallyClosed = !this.isGlassPanelOpen;
            if (wasGlassInitiallyClosed) {
                this.toggleGlassPanel();
            }

            let stepIndex = 0;
            let isSkipped = false;

            const finishSequence = (skipped) => {
                this.isUpgradeSequenceRunning = false;

                // Re-attach glass panel smoothly if it was closed before
                if (wasGlassInitiallyClosed && this.isGlassPanelOpen) {
                    setTimeout(() => {
                        if (this.isGlassPanelOpen) this.toggleGlassPanel();
                    }, 800);
                }

                this.resetCamera();
                if (this.controls) this.controls.enabled = true;
                if (callbacks.onComplete) callbacks.onComplete(skipped);
            };

            const skip = () => {
                if (!this.isUpgradeSequenceRunning || isSkipped) return;
                isSkipped = true;

                // Immediately trigger remaining complete callbacks
                changes.forEach((c, idx) => {
                    const s = this.normalizeSlug(c.categorySlug || c.slotType);
                    if (callbacks.onStepComplete) callbacks.onStepComplete(c, idx, changes.length, s);
                });

                finishSequence(true);
            };

            const processNextStep = () => {
                if (isSkipped || !this.isUpgradeSequenceRunning) return;

                if (stepIndex >= changes.length) {
                    // Final Showcase Step
                    this.audioFX.playPowerSurgeFanfare();
                    this.triggerPowerSurge();

                    // Hero camera pull-back (Desktop: 26, 14, 30; Mobile: 38, 22, 46)
                    const heroPos = this.getDefaultCameraPos();
                    this.animateCameraTo(heroPos, { x: 0, y: 0, z: 0 }, 1.4, () => {
                        setTimeout(() => {
                            finishSequence(false);
                        }, 400);
                    });
                    return;
                }

                const change = changes[stepIndex];
                const currentIdx = stepIndex;
                stepIndex++;

                const slug = this.normalizeSlug(change.categorySlug || change.slotType);
                const stepConfig = this.getComponentFocusAngle(slug);

                if (callbacks.onStepStart) {
                    callbacks.onStepStart(change, currentIdx, changes.length, slug);
                }

                // 1. Play target lock sound & move camera to component
                this.audioFX.playTargetLock();
                this.activeSlot = slug;
                Object.keys(this.hotspotElements).forEach(id => {
                    const el = this.hotspotElements[id];
                    el.classList.toggle('active', id === `hotspot-${slug}`);
                });

                this.animateCameraTo(stepConfig.cameraPos, stepConfig.targetPos, 0.95);

                // 2. After camera swoops in (650ms), trigger component snap sound and 3D install animation
                setTimeout(() => {
                    if (isSkipped) return;
                    this.audioFX.playComponentInstall();
                    this.animateComponentInstall(slug);

                    if (callbacks.onStepComplete) {
                        callbacks.onStepComplete(change, currentIdx, changes.length, slug);
                    }

                    // 3. Pause for dramatic effect before advancing to next part
                    setTimeout(() => {
                        if (isSkipped) return;
                        processNextStep();
                    }, 1300);
                }, 750);
            };

            // Begin sequence
            processNextStep();

            return {
                skip: skip
            };
        }

        bindEvents() {
            window.addEventListener('resize', () => this.onWindowResize());
            setTimeout(() => this.onWindowResize(), 100);
            setTimeout(() => this.onWindowResize(), 400);
        }

        onWindowResize() {
            if (!this.container) return;
            const width = this.container.clientWidth || 800;
            const height = this.container.clientHeight || 640;

            if (width < 600) {
                this.camera.fov = 58;
            } else if (width < 992) {
                this.camera.fov = 46;
            } else {
                this.camera.fov = 36;
            }

            this.camera.aspect = width / height;
            this.camera.updateProjectionMatrix();
            this.renderer.setSize(width, height);
        }

        animate(time) {
            requestAnimationFrame((t) => this.animate(t));

            if (this.isPoweredOn) {
                this.fanMeshes.forEach(item => {
                    item.mesh.rotation[item.axis] += item.speed;
                });
            }

            if (this.autoRotate && this.currentMode === 'studio') {
                this.rigRoot.rotation.y += 0.003 * this.options.autoRotateSpeed;
            }

            if (this.controls && this.controls.update) {
                this.controls.update();
            }

            this.updateHotspots();
            this.renderer.render(this.scene, this.camera);
        }
    }

    window.CaseStudio3D = CaseStudio3D;
})();
