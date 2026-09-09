const fs = require('fs');
const path = require('path');

// Ultra-fast HTTP fetch using Node 24 native fetch with AbortSignal.timeout
async function fetchHtml(url, timeoutMs = 3500) {
  try {
    const res = await fetch(url, {
      signal: AbortSignal.timeout(timeoutMs),
      headers: {
        'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36',
        'Accept': 'text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8',
        'Accept-Language': 'en-US,en;q=0.9',
        'Cache-Control': 'no-cache'
      }
    });

    if (!res.ok) return null;
    const text = await res.text();
    return text;
  } catch {
    return null;
  }
}

// Parse OpenGraph image, JSON-LD Schema price & in-stock status
function parseMetadata(html, url) {
  const meta = {
    url,
    price: null,
    imageUrl: null,
    inStock: true
  };

  if (!html) return meta;

  // 1. Image extraction
  const ogMatch = html.match(/<meta\s+property=["']og:image["']\s+content=["']([^"']+)["']/i) ||
                  html.match(/<meta\s+name=["']twitter:image["']\s+content=["']([^"']+)["']/i) ||
                  html.match(/<meta\s+property=["']og:image:secure_url["']\s+content=["']([^"']+)["']/i);
  if (ogMatch && ogMatch[1] && !ogMatch[1].includes('placeholder') && !ogMatch[1].includes('logo') && ogMatch[1].startsWith('http')) {
    meta.imageUrl = ogMatch[1];
  }

  // 2. Schema.org JSON-LD extraction
  const jsonLdMatches = html.matchAll(/<script\s+type=["']application\/ld\+json["']>([\s\S]*?)<\/script>/gi);
  for (const match of jsonLdMatches) {
    try {
      const parsed = JSON.parse(match[1].trim());
      const item = Array.isArray(parsed) ? parsed[0] : parsed;
      if (item) {
        if (!meta.imageUrl && item.image) {
          const img = Array.isArray(item.image) ? item.image[0] : (typeof item.image === 'string' ? item.image : item.image?.url);
          if (img && img.startsWith('http') && !img.includes('logo')) {
            meta.imageUrl = img;
          }
        }
        if (item.offers) {
          const offer = Array.isArray(item.offers) ? item.offers[0] : item.offers;
          if (offer.price && !meta.price) {
            meta.price = parseFloat(offer.price);
          }
          if (offer.availability) {
            if (offer.availability.includes('OutOfStock') || offer.availability.includes('SoldOut')) {
              meta.inStock = false;
            }
          }
        }
      }
    } catch {}
  }

  // 3. Fallback price via HTML regex
  if (!meta.price) {
    const priceMatch = html.match(/class=["'][^"']*price-current[^"']*["']>[\s\S]*?<strong>\$?(\d+)<\/strong><sup>\.(\d{2})<\/sup>/i) ||
                       html.match(/class=["'][^"']*a-price-whole[^"']*["']>(\d+)<\/span><span class=["']a-price-fraction["']>(\d{2})<\/span>/i) ||
                       html.match(/itemprop=["']price["']\s+content=["']([\d.]+)["']/i);
    if (priceMatch) {
      if (priceMatch[2]) {
        meta.price = parseFloat(`${priceMatch[1]}.${priceMatch[2]}`);
      } else {
        meta.price = parseFloat(priceMatch[1]);
      }
    }
  }

  // 4. Stock check in body
  if (html.includes('Currently unavailable') || 
      html.includes('Temporarily out of stock') || 
      html.includes('Sold Out') ||
      html.includes('Out of Stock')) {
    meta.inStock = false;
  }

  return meta;
}

// Scrape an individual component across all its stores concurrently
async function scrapeComponent(component) {
  console.log(`  -> Scraping: ${component.modelName} [${component.categorySlug.toUpperCase()}]`);

  const storeResults = await Promise.all(
    component.stores.map(async (store) => {
      const html = await fetchHtml(store.url, 3500);
      const parsed = parseMetadata(html, store.url);
      return {
        storeName: store.name,
        productUrl: store.url,
        price: parsed.price || store.defaultPrice,
        inStock: parsed.inStock,
        imageUrl: parsed.imageUrl,
        scrapedAtUtc: new Date().toISOString()
      };
    })
  );

  // Best high-res image
  const validImage = storeResults.find(s => s.imageUrl && !s.imageUrl.includes('placeholder'))?.imageUrl || component.defaultImageUrl;

  return {
    ...component,
    scrapedImageUrl: validImage,
    scrapedStores: storeResults,
    lastScrapedUtc: new Date().toISOString()
  };
}

// Scrape an entire category concurrently
async function scrapeCategory(categorySlug, components) {
  console.log(`\n======================================================`);
  console.log(`🚀 Starting Category Scrape: [${categorySlug.toUpperCase()}] (${components.length} components)`);
  console.log(`======================================================`);

  const startTime = Date.now();
  const results = await Promise.all(components.map(c => scrapeComponent(c)));
  const duration = ((Date.now() - startTime) / 1000).toFixed(2);

  const outDir = path.join(__dirname, 'output');
  if (!fs.existsSync(outDir)) fs.mkdirSync(outDir, { recursive: true });

  const outFile = path.join(outDir, `${categorySlug}.json`);
  fs.writeFileSync(outFile, JSON.stringify(results, null, 2), 'utf-8');

  console.log(`\n✅ Finished [${categorySlug.toUpperCase()}] in ${duration}s! Saved to: ${outFile}`);
  return results;
}

module.exports = {
  scrapeCategory,
  scrapeComponent,
  fetchHtml,
  parseMetadata
};
