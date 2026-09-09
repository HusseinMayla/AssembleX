const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');

// Target hardware items across major components
const HARDWARE_TARGETS = [
  // CPUs
  {
    category: 'cpu',
    model: 'AMD Ryzen 7 7800X3D',
    partNumber: '100-100000910WOF',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BTZB7F88' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113793' },
      { name: 'B&H Photo', url: 'https://www.bhphotovideo.com/c/search?Ntt=AMD+Ryzen+7+7800X3D' }
    ]
  },
  {
    category: 'cpu',
    model: 'Intel Core i9-14900K',
    partNumber: 'BX8071514900K',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGJDKFZ1' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819118462' }
    ]
  },
  // GPUs
  {
    category: 'gpu',
    model: 'NVIDIA GeForce RTX 4080 SUPER 16GB',
    partNumber: 'RTX4080S-16G-FE',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CSG6Z9X2' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814132095' }
    ]
  },
  {
    category: 'gpu',
    model: 'Sapphire NITRO+ AMD Radeon RX 7900 XTX 24GB',
    partNumber: '11322-01-20G',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BNLSW23M' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814202428' }
    ]
  },
  {
    category: 'gpu',
    model: 'ASUS Dual GeForce RTX 4070 SUPER OC 12GB',
    partNumber: 'DUAL-RTX4070S-O12G',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CQRX9ZKY' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814126686' }
    ]
  },
  // RAM
  {
    category: 'ram',
    model: 'Corsair Vengeance RGB DDR5 32GB (2x16GB) 6000MHz CL30',
    partNumber: 'CMH32GX5M2B6000C30',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B15DC2HN' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820236828' }
    ]
  },
  // Storage
  {
    category: 'storage',
    model: 'Samsung 990 PRO 2TB PCIe 4.0 NVMe M.2 SSD',
    partNumber: 'MZ-V9P2T0B/AM',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHJJ9Y77' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820147861' }
    ]
  },
  // Coolers
  {
    category: 'cpu-cooler',
    model: 'NZXT Kraken Elite 360 RGB Liquid Cooler with LCD Display',
    partNumber: 'RL-KN36E-B1',
    stores: [
      { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BY3HNM12' },
      { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835146110' }
    ]
  }
];

async function scrapeStorePage(context, store) {
  const page = await context.newPage();
  let scrapedData = {
    storeName: store.name,
    productUrl: store.url,
    price: null,
    inStock: true,
    imageUrl: null,
    scrapedAtUtc: new Date().toISOString()
  };

  try {
    console.log(`[Playwright] Scraping ${store.name}: ${store.url}`);
    await page.goto(store.url, { waitUntil: 'domcontentloaded', timeout: 12000 });

    // 1. Image extraction with brand logo exclusion
    const extractedImg = await page.evaluate(() => {
      const candidates = [
        document.querySelector('#landingImage')?.src,
        document.querySelector('#imgBlkFront')?.src,
        document.querySelector('.product-view-img-original')?.src,
        document.querySelector('.mainSlideImage')?.src,
        document.querySelector('meta[property="og:image"]')?.content,
        document.querySelector('meta[name="twitter:image"]')?.content,
        document.querySelector('img[data-old-hires]')?.getAttribute('data-old-hires')
      ];

      for (const img of candidates) {
        if (img && 
            !img.includes('logo') && 
            !img.includes('placeholder') && 
            !img.includes('icon') &&
            img.startsWith('http')) {
          return img;
        }
      }
      return null;
    });

    if (extractedImg) {
      scrapedData.imageUrl = extractedImg;
    }

    // 2. Price extraction
    const rawPrice = await page.evaluate(() => {
      const selectors = [
        '#corePrice_feature_div .a-offscreen',
        '.apexPriceToPay .a-offscreen',
        '#priceblock_ourprice',
        '.price-current',
        '.priceView-hero-price span',
        'meta[property="product:price:amount"]'
      ];

      for (const sel of selectors) {
        const el = document.querySelector(sel);
        if (el) {
          const txt = el.content || el.textContent;
          if (txt && txt.trim().length > 0) return txt;
        }
      }
      return null;
    });

    if (rawPrice) {
      const cleanDigits = rawPrice.replace(/,/g, '').match(/\$?(\d+(\.\d{1,2})?)/);
      if (cleanDigits) {
        scrapedData.price = parseFloat(cleanDigits[1]);
      }
    }

    // 3. Stock extraction
    const stockStatus = await page.evaluate(() => {
      const body = document.body.innerText.toLowerCase();
      if (body.includes('currently unavailable') || 
          body.includes('temporarily out of stock') || 
          body.includes('sold out') ||
          body.includes('out of stock')) {
        return false;
      }
      return true;
    });

    scrapedData.inStock = stockStatus;

  } catch (err) {
    console.warn(`[Playwright Notice] ${store.name} (${store.url}): ${err.message}`);
  } finally {
    await page.close();
  }

  return scrapedData;
}

async function main() {
  console.log('--- Starting Playwright Hardware Web Scraper ---');
  const browser = await chromium.launch({
    headless: true,
    args: ['--no-sandbox', '--disable-setuid-sandbox', '--disable-blink-features=AutomationControlled']
  });

  const context = await browser.newContext({
    userAgent: 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36',
    viewport: { width: 1920, height: 1080 }
  });

  const results = [];

  for (const target of HARDWARE_TARGETS) {
    console.log(`Scraping: ${target.model} [${target.category.toUpperCase()}]`);
    const compResult = {
      model: target.model,
      category: target.category,
      partNumber: target.partNumber,
      stores: []
    };

    for (const store of target.stores) {
      const storeData = await scrapeStorePage(context, store);
      compResult.stores.push(storeData);
      await new Promise(r => setTimeout(r, 300));
    }

    results.push(compResult);
  }

  await browser.close();

  const outputPath = path.join(__dirname, 'scraped_hardware_live.json');
  fs.writeFileSync(outputPath, JSON.stringify(results, null, 2), 'utf-8');
  console.log(`[Playwright] Scraping complete! Dataset written to: ${outputPath}`);
}

main().catch(err => {
  console.error('Playwright Scraper Fatal Error:', err);
  process.exit(1);
});
