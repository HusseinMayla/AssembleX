const { chromium } = require('playwright');

async function test() {
  console.log('Launching headless Chromium...');
  const browser = await chromium.launch({ headless: true });
  const page = await browser.newPage();
  await page.goto('https://httpbin.org/get');
  const title = await page.title();
  console.log('Page loaded successfully! Title:', title);
  await browser.close();
}

test().catch(err => {
  console.error('Error:', err);
  process.exit(1);
});
