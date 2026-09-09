const { scrapeCategory } = require('./category_scraper');
const fs = require('fs');
const path = require('path');

// Complete hardware database organized by category (65 total components)
const CATALOG_DATA = {
  // ==================== 1. CPU ====================
  cpu: [
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 7 7800X3D',
      partNumber: '100-100000910WOF',
      socket: 'AM5',
      formFactor: 'Desktop',
      estimatedWattage: 120,
      basePrice: 399.00,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61M3bC8hWmL._AC_SL1500_.jpg',
      specs: { Cores: 8, Threads: 16, BaseClock: '4.2 GHz', BoostClock: '5.0 GHz', L3Cache: '96MB 3D V-Cache', PassMarkScore: 34350, Architecture: 'Zen 4', ProcessNode: '5nm', IntegratedGraphics: 'Radeon Graphics', TDP: '120W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BTZB7F88', defaultPrice: 399.00 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113793', defaultPrice: 389.99 },
        { name: 'Best Buy', url: 'https://www.bestbuy.com/site/searchpage.jsp?st=AMD+Ryzen+7+7800X3D', defaultPrice: 399.00 },
        { name: 'Micro Center', url: 'https://www.microcenter.com/search/search_results.aspx?Ntt=AMD+Ryzen+7+7800X3D', defaultPrice: 379.99 },
        { name: 'B&H Photo', url: 'https://www.bhphotovideo.com/c/search?Ntt=AMD+Ryzen+7+7800X3D', defaultPrice: 399.00 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 9 7950X3D',
      partNumber: '100-100000908WOF',
      socket: 'AM5',
      formFactor: 'Desktop',
      estimatedWattage: 120,
      basePrice: 599.00,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61k1qPskTqL._AC_SL1500_.jpg',
      specs: { Cores: 16, Threads: 32, BaseClock: '4.2 GHz', BoostClock: '5.7 GHz', L3Cache: '128MB 3D V-Cache', PassMarkScore: 62500, Architecture: 'Zen 4', ProcessNode: '5nm', IntegratedGraphics: 'Radeon Graphics', TDP: '120W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BTRH9MNS', defaultPrice: 599.00 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113791', defaultPrice: 589.99 },
        { name: 'Best Buy', url: 'https://www.bestbuy.com/site/searchpage.jsp?st=AMD+Ryzen+9+7950X3D', defaultPrice: 599.00 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 9 7900X',
      partNumber: '100-100000589WOF',
      socket: 'AM5',
      formFactor: 'Desktop',
      estimatedWattage: 170,
      basePrice: 389.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61mQ2oF94jL._AC_SL1500_.jpg',
      specs: { Cores: 12, Threads: 24, BaseClock: '4.7 GHz', BoostClock: '5.6 GHz', L3Cache: '64MB', PassMarkScore: 51800, Architecture: 'Zen 4', ProcessNode: '5nm', IntegratedGraphics: 'Radeon Graphics', TDP: '170W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BBJ59WJ4', defaultPrice: 389.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113769', defaultPrice: 379.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 7 7700X',
      partNumber: '100-100000591WOF',
      socket: 'AM5',
      formFactor: 'Desktop',
      estimatedWattage: 105,
      basePrice: 289.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/616L+D19nUL._AC_SL1500_.jpg',
      specs: { Cores: 8, Threads: 16, BaseClock: '4.5 GHz', BoostClock: '5.4 GHz', L3Cache: '32MB', PassMarkScore: 36200, Architecture: 'Zen 4', ProcessNode: '5nm', IntegratedGraphics: 'Radeon Graphics', TDP: '105W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BBHHT8LY', defaultPrice: 289.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113768', defaultPrice: 279.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 5 7600X',
      partNumber: '100-100000593WOF',
      socket: 'AM5',
      formFactor: 'Desktop',
      estimatedWattage: 105,
      basePrice: 199.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61i8t+eQcEL._AC_SL1500_.jpg',
      specs: { Cores: 6, Threads: 12, BaseClock: '4.7 GHz', BoostClock: '5.3 GHz', L3Cache: '32MB', PassMarkScore: 28500, Architecture: 'Zen 4', ProcessNode: '5nm', IntegratedGraphics: 'Radeon Graphics', TDP: '105W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BBJDS62N', defaultPrice: 199.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113770', defaultPrice: 194.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'AMD',
      modelName: 'AMD Ryzen 7 5700X3D',
      partNumber: '100-100001503WOF',
      socket: 'AM4',
      formFactor: 'Desktop',
      estimatedWattage: 105,
      basePrice: 209.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61y8B3Gq4NL._AC_SL1500_.jpg',
      specs: { Cores: 8, Threads: 16, BaseClock: '3.0 GHz', BoostClock: '4.1 GHz', L3Cache: '96MB 3D V-Cache', PassMarkScore: 26800, Architecture: 'Zen 3', ProcessNode: '7nm', IntegratedGraphics: 'None', TDP: '105W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CQ4H4H7X', defaultPrice: 209.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819113812', defaultPrice: 199.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'Intel',
      modelName: 'Intel Core i9-14900K',
      partNumber: 'BX8071514900K',
      socket: 'LGA1700',
      formFactor: 'Desktop',
      estimatedWattage: 253,
      basePrice: 549.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61Zf1fWfN-L._AC_SL1500_.jpg',
      specs: { Cores: 24, PCores: 8, ECores: 16, Threads: 32, BaseClock: '3.2 GHz', BoostClock: '6.0 GHz', SmartCache: '36MB', PassMarkScore: 60800, Architecture: 'Raptor Lake Refresh', ProcessNode: 'Intel 7 (10nm)', IntegratedGraphics: 'Intel UHD 770', MaxTurboPower: '253W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGJDKFZ1', defaultPrice: 549.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819118462', defaultPrice: 539.99 },
        { name: 'Best Buy', url: 'https://www.bestbuy.com/site/searchpage.jsp?st=Intel+Core+i9-14900K', defaultPrice: 549.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'Intel',
      modelName: 'Intel Core i7-14700K',
      partNumber: 'BX8071514700K',
      socket: 'LGA1700',
      formFactor: 'Desktop',
      estimatedWattage: 253,
      basePrice: 389.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61c8aH4vYEL._AC_SL1500_.jpg',
      specs: { Cores: 20, PCores: 8, ECores: 12, Threads: 28, BaseClock: '3.4 GHz', BoostClock: '5.6 GHz', SmartCache: '33MB', PassMarkScore: 53200, Architecture: 'Raptor Lake Refresh', ProcessNode: 'Intel 7 (10nm)', IntegratedGraphics: 'Intel UHD 770', MaxTurboPower: '253W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGJ41C9R', defaultPrice: 389.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819118463', defaultPrice: 379.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'Intel',
      modelName: 'Intel Core i5-14600K',
      partNumber: 'BX8071514600K',
      socket: 'LGA1700',
      formFactor: 'Desktop',
      estimatedWattage: 181,
      basePrice: 299.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61A8cE+X+cL._AC_SL1500_.jpg',
      specs: { Cores: 14, PCores: 6, ECores: 8, Threads: 20, BaseClock: '3.5 GHz', BoostClock: '5.3 GHz', SmartCache: '24MB', PassMarkScore: 39500, Architecture: 'Raptor Lake Refresh', ProcessNode: 'Intel 7 (10nm)', IntegratedGraphics: 'Intel UHD 770', MaxTurboPower: '181W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGJ41W57', defaultPrice: 299.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819118464', defaultPrice: 289.99 }
      ]
    },
    {
      categorySlug: 'cpu',
      manufacturer: 'Intel',
      modelName: 'Intel Core i5-13400F',
      partNumber: 'BX8071513400F',
      socket: 'LGA1700',
      formFactor: 'Desktop',
      estimatedWattage: 65,
      basePrice: 159.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/51w9hE9gC9L._AC_SL1200_.jpg',
      specs: { Cores: 10, PCores: 6, ECores: 4, Threads: 16, BaseClock: '2.5 GHz', BoostClock: '4.6 GHz', SmartCache: '20MB', PassMarkScore: 25400, Architecture: 'Raptor Lake', ProcessNode: 'Intel 7 (10nm)', IntegratedGraphics: 'None', MaxTurboPower: '148W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BN61PY5W', defaultPrice: 159.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16819118430', defaultPrice: 149.99 }
      ]
    }
  ],

  // ==================== 2. GPU ====================
  gpu: [
    {
      categorySlug: 'gpu',
      manufacturer: 'NVIDIA',
      modelName: 'NVIDIA GeForce RTX 4090 24GB Founders Edition',
      partNumber: '900-1G136-2530-000',
      socket: 'PCIe 4.0 x16',
      formFactor: '3.5-Slot Triple Fan (304mm)',
      estimatedWattage: 450,
      basePrice: 1699.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71Y8a7Q1XyL._AC_SL1500_.jpg',
      specs: { VRAM: '24GB GDDR6X', CUDACores: 16384, MemoryBus: '384-bit', BaseClock: '2235 MHz', BoostClock: '2520 MHz', Bandwidth: '1008 GB/s', TimeSpyScore: 36500, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BG956TL3', defaultPrice: 1699.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814132087', defaultPrice: 1689.99 },
        { name: 'Best Buy', url: 'https://www.bestbuy.com/site/searchpage.jsp?st=NVIDIA+GeForce+RTX+4090+24GB', defaultPrice: 1699.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'ASUS',
      modelName: 'ASUS ROG Strix GeForce RTX 4090 OC Edition 24GB',
      partNumber: 'ROG-STRIX-RTX4090-O24G-GAMING',
      socket: 'PCIe 4.0 x16',
      formFactor: '3.5-Slot Triple Fan (357mm)',
      estimatedWattage: 450,
      basePrice: 1999.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81xUu3vV5SL._AC_SL1500_.jpg',
      specs: { VRAM: '24GB GDDR6X', CUDACores: 16384, MemoryBus: '384-bit', BaseClock: '2235 MHz', BoostClock: '2640 MHz (OC)', Bandwidth: '1008 GB/s', TimeSpyScore: 37800, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHD7615B', defaultPrice: 1999.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814126593', defaultPrice: 1979.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'NVIDIA',
      modelName: 'NVIDIA GeForce RTX 4080 SUPER 16GB',
      partNumber: 'RTX4080S-16G-FE',
      socket: 'PCIe 4.0 x16',
      formFactor: '3-Slot Triple Fan (304mm)',
      estimatedWattage: 320,
      basePrice: 999.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71Uq+uB6BVL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6X', CUDACores: 10240, MemoryBus: '256-bit', BaseClock: '2295 MHz', BoostClock: '2550 MHz', Bandwidth: '736 GB/s', TimeSpyScore: 28500, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CSG6Z9X2', defaultPrice: 999.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814132095', defaultPrice: 989.99 },
        { name: 'Best Buy', url: 'https://www.bestbuy.com/site/searchpage.jsp?st=NVIDIA+GeForce+RTX+4080+SUPER+16GB', defaultPrice: 999.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'MSI',
      modelName: 'MSI Gaming X Slim GeForce RTX 4080 SUPER 16GB',
      partNumber: 'G4080S-16GXS',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.5-Slot TRI FROZR 3 (322mm)',
      estimatedWattage: 320,
      basePrice: 1049.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71zV1S9PzNL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6X', CUDACores: 10240, MemoryBus: '256-bit', BaseClock: '2295 MHz', BoostClock: '2610 MHz', Bandwidth: '736 GB/s', TimeSpyScore: 29100, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CSG85Z1R', defaultPrice: 1049.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814137887', defaultPrice: 1039.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'Gigabyte',
      modelName: 'Gigabyte GeForce RTX 4070 Ti SUPER Gaming OC 16GB',
      partNumber: 'GV-N407TSGAMING OC-16GD',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.5-Slot WINDFORCE (300mm)',
      estimatedWattage: 285,
      basePrice: 799.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71-oVj6F4BL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6X', CUDACores: 8448, MemoryBus: '256-bit', BaseClock: '2340 MHz', BoostClock: '2655 MHz', Bandwidth: '672 GB/s', TimeSpyScore: 24600, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CSJYBG6J', defaultPrice: 799.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814932675', defaultPrice: 789.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'ASUS',
      modelName: 'ASUS Dual GeForce RTX 4070 SUPER OC 12GB',
      partNumber: 'DUAL-RTX4070S-O12G',
      socket: 'PCIe 4.0 x16',
      formFactor: 'Dual-Slot Dual Fan (267mm)',
      estimatedWattage: 220,
      basePrice: 599.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81xU9E6P3wL._AC_SL1500_.jpg',
      specs: { VRAM: '12GB GDDR6X', CUDACores: 7168, MemoryBus: '192-bit', BaseClock: '1980 MHz', BoostClock: '2550 MHz', Bandwidth: '504 GB/s', TimeSpyScore: 21100, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 16-pin 12VHPWR' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CQRX9ZKY', defaultPrice: 599.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814126686', defaultPrice: 589.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'MSI',
      modelName: 'MSI Ventus 2X GeForce RTX 4060 Ti 16GB',
      partNumber: 'RTX4060TI-V2X-16G',
      socket: 'PCIe 4.0 x8',
      formFactor: 'Dual-Slot Dual Fan (199mm)',
      estimatedWattage: 165,
      basePrice: 449.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71h6l7hN5TL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6', CUDACores: 4352, MemoryBus: '128-bit', BaseClock: '2310 MHz', BoostClock: '2565 MHz', Bandwidth: '288 GB/s', TimeSpyScore: 13800, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CC9L5577', defaultPrice: 449.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814137817', defaultPrice: 439.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'Zotac',
      modelName: 'Zotac Gaming GeForce RTX 4060 8GB Twin Edge',
      partNumber: 'ZT-D40600E-10M',
      socket: 'PCIe 4.0 x8',
      formFactor: 'Compact Dual-Slot (222mm)',
      estimatedWattage: 115,
      basePrice: 299.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71uV9G2s3iL._AC_SL1500_.jpg',
      specs: { VRAM: '8GB GDDR6', CUDACores: 3072, MemoryBus: '128-bit', BaseClock: '1830 MHz', BoostClock: '2460 MHz', Bandwidth: '272 GB/s', TimeSpyScore: 10600, DLSS: 'DLSS 3.5 Frame Gen', RayTracing: '3rd Gen RT Cores', PowerConnectors: '1x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C7J2VTY3', defaultPrice: 299.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814500557', defaultPrice: 294.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'Sapphire',
      modelName: 'Sapphire NITRO+ AMD Radeon RX 7900 XTX 24GB',
      partNumber: '11322-01-20G',
      socket: 'PCIe 4.0 x16',
      formFactor: '3.5-Slot Tri-X Triple Fan (320mm)',
      estimatedWattage: 355,
      basePrice: 979.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81oD2Vf8KDL._AC_SL1500_.jpg',
      specs: { VRAM: '24GB GDDR6', StreamProcessors: 6144, MemoryBus: '384-bit', BaseClock: '1855 MHz', BoostClock: '2680 MHz', Bandwidth: '960 GB/s', TimeSpyScore: 31200, FSR: 'AMD FSR 3.1', RayTracing: '2nd Gen Ray Accelerators', PowerConnectors: '3x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BNLSW23M', defaultPrice: 979.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814202428', defaultPrice: 969.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'PowerColor',
      modelName: 'PowerColor Hellhound AMD Radeon RX 7900 XT 20GB',
      partNumber: 'RX7900XT-20G-L/OC',
      socket: 'PCIe 4.0 x16',
      formFactor: '3-Slot Triple Fan (320mm)',
      estimatedWattage: 315,
      basePrice: 699.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81U6Yf8j8GL._AC_SL1500_.jpg',
      specs: { VRAM: '20GB GDDR6', StreamProcessors: 5376, MemoryBus: '320-bit', BaseClock: '1500 MHz', BoostClock: '2395 MHz', Bandwidth: '800 GB/s', TimeSpyScore: 26100, FSR: 'AMD FSR 3.1', RayTracing: '2nd Gen Ray Accelerators', PowerConnectors: '2x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BNV91V2Z', defaultPrice: 699.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814131808', defaultPrice: 689.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'ASRock',
      modelName: 'ASRock Steel Legend AMD Radeon RX 7900 GRE 16GB',
      partNumber: 'RX7900GRE-SL-16GO',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.8-Slot Triple Fan (304mm)',
      estimatedWattage: 260,
      basePrice: 549.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81n2P4H1vOL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6', StreamProcessors: 5120, MemoryBus: '256-bit', BaseClock: '1880 MHz', BoostClock: '2333 MHz', Bandwidth: '576 GB/s', TimeSpyScore: 22400, FSR: 'AMD FSR 3.1', RayTracing: '2nd Gen Ray Accelerators', PowerConnectors: '2x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CVZ6ZFYH', defaultPrice: 549.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814930119', defaultPrice: 539.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'XFX',
      modelName: 'XFX Speedster QICK 319 AMD Radeon RX 7800 XT 16GB',
      partNumber: 'RX-78TQICKF9',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.5-Slot Triple Fan (335mm)',
      estimatedWattage: 263,
      basePrice: 489.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71a7C4P0TCL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6', StreamProcessors: 3840, MemoryBus: '256-bit', BaseClock: '1805 MHz', BoostClock: '2430 MHz', Bandwidth: '624 GB/s', TimeSpyScore: 19800, FSR: 'AMD FSR 3.1', RayTracing: '2nd Gen Ray Accelerators', PowerConnectors: '2x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGM92TWK', defaultPrice: 489.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814150882', defaultPrice: 479.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'Sapphire',
      modelName: 'Sapphire Pulse AMD Radeon RX 7700 XT 12GB',
      partNumber: '11335-04-20G',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.5-Slot Dual Fan (280mm)',
      estimatedWattage: 245,
      basePrice: 399.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71r6c+5uUBL._AC_SL1500_.jpg',
      specs: { VRAM: '12GB GDDR6', StreamProcessors: 3456, MemoryBus: '192-bit', BaseClock: '1700 MHz', BoostClock: '2544 MHz', Bandwidth: '432 GB/s', TimeSpyScore: 16900, FSR: 'AMD FSR 3.1', RayTracing: '2nd Gen Ray Accelerators', PowerConnectors: '2x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CGRMN96K', defaultPrice: 399.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814202432', defaultPrice: 389.99 }
      ]
    },
    {
      categorySlug: 'gpu',
      manufacturer: 'Sparkle',
      modelName: 'Sparkle Intel Arc A770 Titan OC Edition 16GB',
      partNumber: 'SA770T-16GOC',
      socket: 'PCIe 4.0 x16',
      formFactor: '2.5-Slot Triple Fan (305mm)',
      estimatedWattage: 225,
      basePrice: 289.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61K5Q0l26kL._AC_SL1500_.jpg',
      specs: { VRAM: '16GB GDDR6', XeCores: 32, Shaders: 4096, MemoryBus: '256-bit', BaseClock: '2100 MHz', BoostClock: '2300 MHz', Bandwidth: '560 GB/s', TimeSpyScore: 13200, XeSS: 'Intel XeSS AI Upscaling', RayTracing: '32 Ray Tracing Units', PowerConnectors: '2x 8-pin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CL7V42R2', defaultPrice: 289.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16814993006', defaultPrice: 279.99 }
      ]
    }
  ],

  // ==================== 3. RAM ====================
  ram: [
    {
      categorySlug: 'ram',
      manufacturer: 'Corsair',
      modelName: 'Corsair Vengeance RGB DDR5 32GB (2x16GB) 6000MHz CL30',
      partNumber: 'CMH32GX5M2B6000C30',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 15,
      basePrice: 119.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61r5a3K3f6L._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR5-6000 MT/s', Timings: '30-36-36-76', CasLatency: 'CL30', FirstWordLatency: '10.0 ns', Voltage: '1.35V', Profile: 'AMD EXPO & Intel XMP 3.0', HeatSpreader: 'Anodized Aluminum Ten-Zone RGB' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B15DC2HN', defaultPrice: 119.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820236828', defaultPrice: 114.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'G.Skill',
      modelName: 'G.Skill Trident Z5 Neo RGB DDR5 32GB (2x16GB) 6000MHz CL30',
      partNumber: 'F5-6000J3038F16GX2-TZ5NR',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 15,
      basePrice: 114.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61N+f2K2eWL._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR5-6000 MT/s', Timings: '30-38-38-96', CasLatency: 'CL30', FirstWordLatency: '10.0 ns', Voltage: '1.35V', Profile: 'AMD EXPO Optimized', HeatSpreader: 'Matte Black Streamlined RGB' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BF8FVL1H', defaultPrice: 114.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820374427', defaultPrice: 112.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'Corsair',
      modelName: 'Corsair Dominator Titanium RGB DDR5 64GB (2x32GB) 6000MHz CL30',
      partNumber: 'CMP64GX5M2B6000C30',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 20,
      basePrice: 249.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61uFq7k5GCL._AC_SL1500_.jpg',
      specs: { Capacity: '64GB (2 x 32GB)', Speed: 'DDR5-6000 MT/s', Timings: '30-36-36-76', CasLatency: 'CL30', FirstWordLatency: '10.0 ns', Voltage: '1.40V', Profile: 'Intel XMP 3.0 & AMD EXPO', HeatSpreader: 'Forged Aluminum Interchangeable Top' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CHPZKV57', defaultPrice: 249.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820982054', defaultPrice: 244.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'TeamGroup',
      modelName: 'TeamGroup T-Force Delta RGB DDR5 32GB (2x16GB) 6400MHz CL32',
      partNumber: 'FF3D532G6400HC32BDC01',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 16,
      basePrice: 109.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61sOqFhG9HL._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR5-6400 MT/s', Timings: '32-39-39-84', CasLatency: 'CL32', FirstWordLatency: '10.0 ns', Voltage: '1.40V', Profile: 'Intel XMP 3.0', HeatSpreader: 'Stealth Geometry 120° Ultra-Wide RGB' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B3HHB3ZP', defaultPrice: 109.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820331846', defaultPrice: 105.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'Kingston',
      modelName: 'Kingston FURY Beast DDR5 32GB (2x16GB) 5600MHz CL36',
      partNumber: 'KF556C36BBEK2-32',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 14,
      basePrice: 99.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61J6o2wLTTL._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR5-5600 MT/s', Timings: '36-38-38-80', CasLatency: 'CL36', FirstWordLatency: '12.8 ns', Voltage: '1.25V', Profile: 'Intel XMP 3.0 & AMD EXPO', HeatSpreader: 'Low-Profile Black Asymmetric' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09T94NL5T', defaultPrice: 99.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820242686', defaultPrice: 96.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'Crucial',
      modelName: 'Crucial Pro DDR5 32GB (2x16GB) 5600MHz CL46',
      partNumber: 'CP2K16G56C46U5',
      socket: 'DDR5',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 12,
      basePrice: 84.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61fWqE8jYLL._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR5-5600 MT/s', Timings: '46-45-45-90', CasLatency: 'CL46', FirstWordLatency: '16.4 ns', Voltage: '1.1V', Profile: 'JEDEC / Intel XMP 3.0 / AMD EXPO', HeatSpreader: 'Low-Profile Matte Black Aluminum' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C29R9LNL', defaultPrice: 84.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820156323', defaultPrice: 81.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'Corsair',
      modelName: 'Corsair Vengeance LPX DDR4 32GB (2x16GB) 3600MHz CL18',
      partNumber: 'CMK32GX4M2D3600C18',
      socket: 'DDR4',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 10,
      basePrice: 64.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61b7Ue8R5gL._AC_SL1500_.jpg',
      specs: { Capacity: '32GB (2 x 16GB)', Speed: 'DDR4-3600 MT/s', Timings: '18-22-22-42', CasLatency: 'CL18', FirstWordLatency: '10.0 ns', Voltage: '1.35V', Profile: 'Intel XMP 2.0', HeatSpreader: 'Pure Aluminum Low-Profile' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B07ZPLM1R1', defaultPrice: 64.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820236596', defaultPrice: 62.99 }
      ]
    },
    {
      categorySlug: 'ram',
      manufacturer: 'G.Skill',
      modelName: 'G.Skill Ripjaws V DDR4 16GB (2x8GB) 3200MHz CL16',
      partNumber: 'F4-3200C16D-16GVKB',
      socket: 'DDR4',
      formFactor: 'DIMM 288-pin',
      estimatedWattage: 8,
      basePrice: 38.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61hH1T2O5ML._AC_SL1500_.jpg',
      specs: { Capacity: '16GB (2 x 8GB)', Speed: 'DDR4-3200 MT/s', Timings: '16-18-18-38', CasLatency: 'CL16', FirstWordLatency: '10.0 ns', Voltage: '1.35V', Profile: 'Intel XMP 2.0', HeatSpreader: 'Classic Black Fin' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B015FXXBW0', defaultPrice: 38.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820231941', defaultPrice: 36.99 }
      ]
    }
  ],

  // ==================== 4. STORAGE ====================
  storage: [
    {
      categorySlug: 'storage',
      manufacturer: 'Samsung',
      modelName: 'Samsung 990 PRO 2TB PCIe 4.0 NVMe M.2 SSD',
      partNumber: 'MZ-V9P2T0B/AM',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 10,
      basePrice: 169.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71ZpTfB2P9L._AC_SL1500_.jpg',
      specs: { Capacity: '2TB', Interface: 'PCIe Gen 4.0 x4, NVMe 2.0', SequentialRead: '7,450 MB/s', SequentialWrite: '6,900 MB/s', RandomReadIOPS: '1,400,000 IOPS', RandomWriteIOPS: '1,550,000 IOPS', Endurance: '1,200 TBW', Controller: 'Samsung Pascal', DRAMCache: '2GB LPDDR4', NAND: 'Samsung V-NAND TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHJJ9Y77', defaultPrice: 169.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820147861', defaultPrice: 164.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Samsung',
      modelName: 'Samsung 990 PRO 4TB PCIe 4.0 NVMe M.2 SSD',
      partNumber: 'MZ-V9P4T0B/AM',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 11,
      basePrice: 319.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71ZpTfB2P9L._AC_SL1500_.jpg',
      specs: { Capacity: '4TB', Interface: 'PCIe Gen 4.0 x4, NVMe 2.0', SequentialRead: '7,450 MB/s', SequentialWrite: '6,900 MB/s', RandomReadIOPS: '1,600,000 IOPS', RandomWriteIOPS: '1,550,000 IOPS', Endurance: '2,400 TBW', Controller: 'Samsung Pascal', DRAMCache: '4GB LPDDR4', NAND: 'Samsung V-NAND TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CHGT1KFJ', defaultPrice: 319.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820147879', defaultPrice: 309.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Western Digital',
      modelName: 'WD_BLACK SN850X 2TB PCIe 4.0 NVMe M.2 SSD',
      partNumber: 'WDS200T2X0E',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 9,
      basePrice: 154.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71k3zD+D7yL._AC_SL1500_.jpg',
      specs: { Capacity: '2TB', Interface: 'PCIe Gen 4.0 x4, NVMe 1.4', SequentialRead: '7,300 MB/s', SequentialWrite: '6,600 MB/s', RandomReadIOPS: '1,200,000 IOPS', RandomWriteIOPS: '1,100,000 IOPS', Endurance: '1,200 TBW', Controller: 'SanDisk Proprietary', DRAMCache: '2GB DDR4', NAND: 'BiCS5 112-Layer 3D TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B7CMZ3QH', defaultPrice: 154.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820250247', defaultPrice: 149.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Crucial',
      modelName: 'Crucial T700 2TB PCIe 5.0 NVMe M.2 SSD',
      partNumber: 'CT2000T700SSD3',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 14,
      basePrice: 279.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61kM2T+T3LL._AC_SL1500_.jpg',
      specs: { Capacity: '2TB', Interface: 'PCIe Gen 5.0 x4, NVMe 2.0', SequentialRead: '12,400 MB/s', SequentialWrite: '11,800 MB/s', RandomReadIOPS: '1,500,000 IOPS', RandomWriteIOPS: '1,500,000 IOPS', Endurance: '1,200 TBW', Controller: 'Phison E26', DRAMCache: '4GB LPDDR4', NAND: 'Micron 232-Layer 3D TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C3K7W9SG', defaultPrice: 279.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820156345', defaultPrice: 269.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Kingston',
      modelName: 'Kingston KC3000 2TB PCIe 4.0 NVMe M.2 SSD',
      partNumber: 'SKC3000D/2048G',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 9,
      basePrice: 149.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71Y+z6kE4SL._AC_SL1500_.jpg',
      specs: { Capacity: '2TB', Interface: 'PCIe Gen 4.0 x4, NVMe 1.4', SequentialRead: '7,000 MB/s', SequentialWrite: '7,000 MB/s', RandomReadIOPS: '1,000,000 IOPS', RandomWriteIOPS: '1,000,000 IOPS', Endurance: '1,600 TBW', Controller: 'Phison E18', DRAMCache: '2GB DDR4', NAND: 'Micron 176-Layer 3D TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09K7DRMSC', defaultPrice: 149.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820242660', defaultPrice: 144.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Crucial',
      modelName: 'Crucial P3 Plus 1TB PCIe 4.0 3D NAND NVMe M.2',
      partNumber: 'CT1000P3PSSD8',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 8,
      basePrice: 68.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61q4E1K8r8L._AC_SL1500_.jpg',
      specs: { Capacity: '1TB', Interface: 'PCIe Gen 4.0 x4, NVMe 1.4', SequentialRead: '5,000 MB/s', SequentialWrite: '3,600 MB/s', RandomReadIOPS: '650,000 IOPS', RandomWriteIOPS: '800,000 IOPS', Endurance: '220 TBW', Controller: 'Phison E21T (DRAM-less)', NAND: 'Micron 176-Layer QLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B25NXWC7', defaultPrice: 68.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820156300', defaultPrice: 66.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'TeamGroup',
      modelName: 'TeamGroup MP44L 1TB PCIe 4.0 NVMe M.2 SSD',
      partNumber: 'TM8FPK001T0C101',
      socket: 'M.2 M-Key',
      formFactor: 'M.2 2280',
      estimatedWattage: 7,
      basePrice: 59.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71vC9H3r2ML._AC_SL1500_.jpg',
      specs: { Capacity: '1TB', Interface: 'PCIe Gen 4.0 x4, NVMe 1.4', SequentialRead: '5,000 MB/s', SequentialWrite: '4,500 MB/s', RandomReadIOPS: '520,000 IOPS', RandomWriteIOPS: '550,000 IOPS', Endurance: '600 TBW', Controller: 'Maxio MAP1602', NAND: 'YMTC 128-Layer TLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0B9Y3DB2K', defaultPrice: 59.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820331988', defaultPrice: 57.99 }
      ]
    },
    {
      categorySlug: 'storage',
      manufacturer: 'Samsung',
      modelName: 'Samsung 870 EVO 1TB 2.5" SATA III SSD',
      partNumber: 'MZ-77E1T0B/AM',
      socket: 'SATA III',
      formFactor: '2.5-Inch (7mm)',
      estimatedWattage: 4,
      basePrice: 89.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81m8W7F+tVL._AC_SL1500_.jpg',
      specs: { Capacity: '1TB', Interface: 'SATA 6 Gb/s', SequentialRead: '560 MB/s', SequentialWrite: '530 MB/s', RandomReadIOPS: '98,000 IOPS', RandomWriteIOPS: '88,000 IOPS', Endurance: '600 TBW', Controller: 'Samsung MKX', DRAMCache: '1GB LPDDR4', NAND: 'Samsung V-NAND 3bit MLC' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B08QBJ2YMG', defaultPrice: 89.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16820147793', defaultPrice: 86.99 }
      ]
    }
  ],

  // ==================== 5. MOTHERBOARD ====================
  motherboard: [
    {
      categorySlug: 'motherboard',
      manufacturer: 'ASUS',
      modelName: 'ASUS ROG STRIX B650-A GAMING WIFI',
      partNumber: 'ROG-STRIX-B650-A',
      socket: 'AM5',
      formFactor: 'ATX',
      estimatedWattage: 45,
      basePrice: 219.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81xZ9I7m8ZL._AC_SL1500_.jpg',
      specs: { Chipset: 'AMD B650', MemorySlots: 4, MaxMemory: '192GB DDR5-7600+(OC)', PCIeSlots: '1x PCIe 4.0 x16, 1x PCIe 4.0 x16 (x4 mode)', M2Slots: '1x PCIe 5.0 M.2 + 2x PCIe 4.0 M.2', WiFi: 'WiFi 6E + Intel 2.5Gb LAN', PowerDesign: '12+2 Power Stages' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHHVDY4F', defaultPrice: 219.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813119597', defaultPrice: 214.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'MSI',
      modelName: 'MSI MAG B650 TOMAHAWK WIFI',
      partNumber: 'MAG-B650-TOMAHAWK',
      socket: 'AM5',
      formFactor: 'ATX',
      estimatedWattage: 45,
      basePrice: 199.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81r1U1O5vUL._AC_SL1500_.jpg',
      specs: { Chipset: 'AMD B650', MemorySlots: 4, MaxMemory: '192GB DDR5-7600+(OC)', PCIeSlots: '1x PCIe 4.0 x16, 1x PCIe 4.0 x4', M2Slots: '3x PCIe 4.0 M.2', WiFi: 'AMD Wi-Fi 6E + Realtek 2.5G LAN', PowerDesign: '14+2+1 Duet Rail VRM' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHCCN7LS', defaultPrice: 199.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813144557', defaultPrice: 194.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'Gigabyte',
      modelName: 'Gigabyte B650 AORUS ELITE AX',
      partNumber: 'B650-AORUS-ELITE-AX',
      socket: 'AM5',
      formFactor: 'ATX',
      estimatedWattage: 45,
      basePrice: 189.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81Q1y1T5TQL._AC_SL1500_.jpg',
      specs: { Chipset: 'AMD B650', MemorySlots: 4, MaxMemory: '192GB DDR5-8000(OC)', PCIeSlots: '1x PCIe 4.0 x16, 2x PCIe 3.0 x1', M2Slots: '1x PCIe 5.0 M.2 + 2x PCIe 4.0 M.2', WiFi: 'Intel Wi-Fi 6E + 2.5GbE LAN', PowerDesign: '14+2+1 Twin Digital VRM' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BH7G19PN', defaultPrice: 189.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813145412', defaultPrice: 184.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'ASRock',
      modelName: 'ASRock B650M Pro RS WiFi',
      partNumber: 'B650M-PRO-RS-WIFI',
      socket: 'AM5',
      formFactor: 'Micro-ATX',
      estimatedWattage: 35,
      basePrice: 139.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81QW2aR2pVL._AC_SL1500_.jpg',
      specs: { Chipset: 'AMD B650', MemorySlots: 4, MaxMemory: '192GB DDR5-7200+(OC)', PCIeSlots: '1x PCIe 4.0 x16, 1x PCIe 3.0 x16', M2Slots: '1x Blazing M.2 (PCIe Gen5) + 2x Hyper M.2 (PCIe Gen4)', WiFi: 'Wi-Fi 6E + Dragon 2.5G LAN', PowerDesign: '8+2+1 Power Phase' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C3T4TY83', defaultPrice: 139.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813162130', defaultPrice: 134.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'ASUS',
      modelName: 'ASUS ROG MAXIMUS Z790 HERO',
      partNumber: 'ROG-MAXIMUS-Z790-HERO',
      socket: 'LGA1700',
      formFactor: 'ATX',
      estimatedWattage: 65,
      basePrice: 599.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81y5e0T6WQL._AC_SL1500_.jpg',
      specs: { Chipset: 'Intel Z790', MemorySlots: 4, MaxMemory: '192GB DDR5-7800+(OC)', PCIeSlots: '2x PCIe 5.0 x16, 1x PCIe 4.0 x16', M2Slots: '5x M.2 Slots (1x PCIe 5.0 via ROG Hyper M.2 card)', WiFi: 'WiFi 6E + Intel 2.5Gb LAN + Dual Thunderbolt 4', PowerDesign: '20+1 Power Stages (90A)' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHD83D7P', defaultPrice: 599.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813119582', defaultPrice: 589.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'MSI',
      modelName: 'MSI PRO Z790-P WIFI',
      partNumber: 'PRO-Z790-P',
      socket: 'LGA1700',
      formFactor: 'ATX',
      estimatedWattage: 50,
      basePrice: 189.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81S6s7f4P+L._AC_SL1500_.jpg',
      specs: { Chipset: 'Intel Z790', MemorySlots: 4, MaxMemory: '192GB DDR5-7200+(OC)', PCIeSlots: '1x PCIe 5.0 x16, 2x PCIe 4.0 x16 (x4, x1)', M2Slots: '4x PCIe 4.0 M.2', WiFi: 'Intel Wi-Fi 6E + 2.5G LAN', PowerDesign: '14+1+1 Duet Rail VRM' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHD8CLH9', defaultPrice: 189.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813144567', defaultPrice: 184.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'Gigabyte',
      modelName: 'Gigabyte Z790 AORUS ELITE AX',
      partNumber: 'Z790-AORUS-ELITE-AX',
      socket: 'LGA1700',
      formFactor: 'ATX',
      estimatedWattage: 50,
      basePrice: 229.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81P8s+w+m+L._AC_SL1500_.jpg',
      specs: { Chipset: 'Intel Z790', MemorySlots: 4, MaxMemory: '192GB DDR5-7600(OC)', PCIeSlots: '1x PCIe 5.0 x16, 2x PCIe 4.0 x4', M2Slots: '4x PCIe 4.0 M.2 with Thermal Guards', WiFi: 'Intel Wi-Fi 6E + 2.5GbE LAN', PowerDesign: '16+1+2 Twin Digital VRM (70A)' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BHC51PGL', defaultPrice: 229.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813145417', defaultPrice: 224.99 }
      ]
    },
    {
      categorySlug: 'motherboard',
      manufacturer: 'MSI',
      modelName: 'MSI B760 GAMING PLUS WIFI',
      partNumber: 'B760-GAMING-PLUS-WIFI',
      socket: 'LGA1700',
      formFactor: 'ATX',
      estimatedWattage: 40,
      basePrice: 149.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/81v7d3O3QUL._AC_SL1500_.jpg',
      specs: { Chipset: 'Intel B760', MemorySlots: 4, MaxMemory: '192GB DDR5-6800+(OC)', PCIeSlots: '1x PCIe 4.0 x16, 1x PCIe 4.0 x4', M2Slots: '2x PCIe 4.0 M.2', WiFi: 'Intel Wi-Fi 6E + 2.5G LAN', PowerDesign: '12+1+1 Duet Rail VRM' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C5R96T9B', defaultPrice: 149.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16813144603', defaultPrice: 144.99 }
      ]
    }
  ],

  // ==================== 6. POWER SUPPLY ====================
  'power-supply': [
    {
      categorySlug: 'power-supply',
      manufacturer: 'Corsair',
      modelName: 'Corsair RM850x (2021) 850W 80 Plus Gold Fully Modular',
      partNumber: 'CP-9020200-NA',
      socket: 'ATX',
      formFactor: 'ATX 160mm',
      estimatedWattage: 0,
      basePrice: 129.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71R2nJ4YQIL._AC_SL1500_.jpg',
      specs: { Wattage: '850W', Efficiency: '80 PLUS Gold Certified', Modular: 'Full Modular', FanSize: '135mm Magnetic Levitation Fan', JapaneseCapacitors: '100% 105°C Rated', Warranty: '10 Years' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B08R5JPTMZ', defaultPrice: 129.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817139272', defaultPrice: 124.99 }
      ]
    },
    {
      categorySlug: 'power-supply',
      manufacturer: 'Corsair',
      modelName: 'Corsair RM1000x Shift 1000W 80+ Gold ATX 3.0 Modular',
      partNumber: 'CP-9020253-NA',
      socket: 'ATX 3.0',
      formFactor: 'ATX Side-Interface (180mm)',
      estimatedWattage: 0,
      basePrice: 179.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71O6R8T4ZUL._AC_SL1500_.jpg',
      specs: { Wattage: '1000W', Efficiency: '80 PLUS Gold & Cybenetics Platinum', Modular: 'Side-Mounted Full Modular', PCIe5_12VHPWR: 'Included Native 600W 12VHPWR Cable', FanSize: '140mm FDB Fan with Zero RPM', Warranty: '10 Years' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BP8GL77K', defaultPrice: 179.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817139304', defaultPrice: 174.99 }
      ]
    },
    {
      categorySlug: 'power-supply',
      manufacturer: 'Seasonic',
      modelName: 'Seasonic FOCUS GX-750 750W 80+ Gold Modular',
      partNumber: 'FOCUS-GX-750',
      socket: 'ATX',
      formFactor: 'Compact ATX (140mm)',
      estimatedWattage: 0,
      basePrice: 109.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71O3W5J6VLL._AC_SL1500_.jpg',
      specs: { Wattage: '750W', Efficiency: '80 PLUS Gold Certified', Modular: 'Full Modular', FanSize: '120mm Fluid Dynamic Bearing', FanControl: 'Hybrid Silent Fan Control', Warranty: '10 Years' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B077J9QTDR', defaultPrice: 109.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817151187', defaultPrice: 104.99 }
      ]
    },
    {
      categorySlug: 'power-supply',
      manufacturer: 'Seasonic',
      modelName: 'Seasonic VERTEX GX-1000 1000W ATX 3.0 PCIe 5.0 80+ Gold',
      partNumber: 'VERTEX-GX-1000',
      socket: 'ATX 3.0',
      formFactor: 'ATX (160mm)',
      estimatedWattage: 0,
      basePrice: 199.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71W8Q8p+YQL._AC_SL1500_.jpg',
      specs: { Wattage: '1000W', Efficiency: '80 PLUS Gold Certified', Modular: 'Full Modular', PCIe5_12VHPWR: 'Native 16-pin PCIe 5.0 Cable', FanSize: '135mm FDB Fan', Warranty: '12 Years Seasonic Warranty' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BLYY53N4', defaultPrice: 199.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817151259', defaultPrice: 194.99 }
      ]
    },
    {
      categorySlug: 'power-supply',
      manufacturer: 'be quiet!',
      modelName: 'be quiet! Pure Power 12 M 850W 80+ Gold ATX 3.0',
      partNumber: 'BN344',
      socket: 'ATX 3.0',
      formFactor: 'ATX (160mm)',
      estimatedWattage: 0,
      basePrice: 119.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71X8k8X4+UL._AC_SL1500_.jpg',
      specs: { Wattage: '850W', Efficiency: '80 PLUS Gold (up to 93.1%)', Modular: 'Full Modular', PCIe5_12VHPWR: '1x 12VHPWR 600W & 4x PCIe 6+2 pin', FanSize: 'Silence-Optimized 120mm be quiet! Fan', Warranty: '10 Years' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BT37H11N', defaultPrice: 119.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817182436', defaultPrice: 114.99 }
      ]
    },
    {
      categorySlug: 'power-supply',
      manufacturer: 'EVGA',
      modelName: 'EVGA SuperNOVA 750 GT 750W 80+ Gold Fully Modular',
      partNumber: '220-GT-0750-Y1',
      socket: 'ATX',
      formFactor: 'Compact ATX (150mm)',
      estimatedWattage: 0,
      basePrice: 99.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71O5Q5R7nSL._AC_SL1500_.jpg',
      specs: { Wattage: '750W', Efficiency: '80 PLUS Gold Certified', Modular: 'Full Modular', FanSize: '135mm FDB Fan with Auto ECO Mode', Warranty: '7 Years' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B088SSX883', defaultPrice: 99.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16817438187', defaultPrice: 94.99 }
      ]
    }
  ],

  // ==================== 7. CASE ====================
  case: [
    {
      categorySlug: 'case',
      manufacturer: 'NZXT',
      modelName: 'NZXT H6 Flow RGB Mid-Tower Dual-Chamber',
      partNumber: 'CC-H61FB-R1',
      socket: 'ATX / Micro-ATX / Mini-ITX',
      formFactor: 'Dual-Chamber Mid-Tower',
      estimatedWattage: 5,
      basePrice: 134.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71dK8X+M7PL._AC_SL1500_.jpg',
      specs: { Material: 'SGCC Steel, Tempered Glass', PreInstalledFans: '3x 120mm RGB Core Intake', MaxGpuLength: '365mm', MaxCpuCoolerHeight: '163mm', RadiatorSupport: 'Top: Up to 360mm / Rear: 120mm', FrontPorts: '1x USB 3.2 Gen 2 Type-C, 2x USB 3.2 Gen 1 Type-A' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C89TRK77', defaultPrice: 134.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16811146353', defaultPrice: 129.99 }
      ]
    },
    {
      categorySlug: 'case',
      manufacturer: 'Lian Li',
      modelName: 'Lian Li O11 Dynamic EVO RGB Mid-Tower',
      partNumber: 'O11DERGBX',
      socket: 'E-ATX / ATX / Micro-ATX / Mini-ITX',
      formFactor: 'Panoramic Dual-Chamber Mid-Tower',
      estimatedWattage: 5,
      basePrice: 169.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71X8Y8W8kQL._AC_SL1500_.jpg',
      specs: { Material: 'Aluminum, 4mm Tempered Glass', PreInstalledFans: 'None (Showcase Chassis)', MaxGpuLength: '455mm', MaxCpuCoolerHeight: '167mm', RadiatorSupport: 'Top/Side/Bottom: Up to 420mm/360mm', RgbStrips: 'Dual L-shaped ARGB light strips' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CP27H8LN', defaultPrice: 169.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16811112607', defaultPrice: 164.99 }
      ]
    },
    {
      categorySlug: 'case',
      manufacturer: 'Corsair',
      modelName: 'Corsair 4000D Airflow Tempered Glass Mid-Tower',
      partNumber: 'CC-9011200-WW',
      socket: 'ATX / Micro-ATX / Mini-ITX',
      formFactor: 'Mid-Tower',
      estimatedWattage: 5,
      basePrice: 89.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71y0y7G11dL._AC_SL1500_.jpg',
      specs: { Material: 'Steel, Plastic, Tempered Glass', FrontPanel: 'High-Airflow Geometric Mesh', PreInstalledFans: '2x 120mm Corsair AirGuide', MaxGpuLength: '360mm', MaxCpuCoolerHeight: '170mm', RadiatorSupport: 'Front: Up to 360mm / Top: Up to 280mm' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B08C7BGV3D', defaultPrice: 89.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16811139156', defaultPrice: 84.99 }
      ]
    },
    {
      categorySlug: 'case',
      manufacturer: 'Fractal Design',
      modelName: 'Fractal Design North Charcoal Black Walnut Mesh',
      partNumber: 'FD-C-NOR1C-01',
      socket: 'ATX / Micro-ATX / Mini-ITX',
      formFactor: 'Mid-Tower',
      estimatedWattage: 5,
      basePrice: 139.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71T7d+q4WML._AC_SL1500_.jpg',
      specs: { Material: 'Steel, Genuine FSC-Certified Solid Walnut Wood', FrontPanel: 'Real Walnut Slats', PreInstalledFans: '2x 140mm Aspect PWM Fans', MaxGpuLength: '355mm', MaxCpuCoolerHeight: '170mm', RadiatorSupport: 'Front: Up to 360mm / Top: 240mm' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09V8BR5Y8', defaultPrice: 139.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16811352204', defaultPrice: 134.99 }
      ]
    },
    {
      categorySlug: 'case',
      manufacturer: 'Montech',
      modelName: 'Montech AIR 903 MAX High Airflow Mid-Tower',
      partNumber: 'AIR 903 MAX (B)',
      socket: 'E-ATX / ATX / Micro-ATX / Mini-ITX',
      formFactor: 'High Airflow Mid-Tower',
      estimatedWattage: 6,
      basePrice: 75.00,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71Z8d8W8rQL._AC_SL1500_.jpg',
      specs: { Material: 'Steel, Tempered Glass', FrontPanel: '51% Ultra-Dense Mesh Porosity', PreInstalledFans: '3x 140mm HP140 ARGB + 1x 140mm HP140 PWM', MaxGpuLength: '400mm', MaxCpuCoolerHeight: '180mm', RadiatorSupport: 'Top & Front: Up to 360mm' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0CB27K6NL', defaultPrice: 75.00 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16811970003', defaultPrice: 72.99 }
      ]
    }
  ],

  // ==================== 8. CPU COOLER ====================
  'cpu-cooler': [
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'NZXT',
      modelName: 'NZXT Kraken Elite 360 RGB Liquid Cooler with LCD Display',
      partNumber: 'RL-KN36E-B1',
      socket: 'LGA1700 / AM5 / AM4 / LGA1200',
      formFactor: '360mm AIO Liquid Cooler',
      estimatedWattage: 20,
      basePrice: 279.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61fWqM1F5LL._AC_SL1500_.jpg',
      specs: { RadiatorSize: '360mm (120 x 394 x 27mm)', Screen: '2.36" Wide-Angle TFT-LCD (640x640, 60 Hz)', Fans: '3x F120 RGB Core (500-1,800 RPM)', PumpSpeed: '800 - 2,800 RPM', NoiseLevel: '17.9 - 30.6 dBA', MaxTdp: '300W+' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0BY3HNM12', defaultPrice: 279.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835146110', defaultPrice: 274.99 }
      ]
    },
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'Corsair',
      modelName: 'Corsair iCUE LINK H150i RGB 360mm Liquid CPU Cooler',
      partNumber: 'CW-9061003-WW',
      socket: 'LGA1700 / AM5 / AM4',
      formFactor: '360mm AIO Liquid Cooler',
      estimatedWattage: 22,
      basePrice: 239.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71X8k8X4+UL._AC_SL1500_.jpg',
      specs: { RadiatorSize: '360mm Aluminum', Fans: '3x QX120 RGB Magnetic Dome Fans', SingleCableSystem: 'iCUE LINK Single-Cable Ecosystem', PumpSpeed: 'PWM Controlled High Flow Pump', NoiseLevel: '10 - 36 dBA', MaxTdp: '300W+' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B0C68853X4', defaultPrice: 239.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835181362', defaultPrice: 234.99 }
      ]
    },
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'Arctic',
      modelName: 'Arctic Liquid Freezer III 360 A-RGB High Performance AIO',
      partNumber: 'ACFRE00144A',
      socket: 'LGA1700 / LGA1851 / AM5 / AM4',
      formFactor: '360mm Extra-Thick AIO (38mm Radiator)',
      estimatedWattage: 18,
      basePrice: 109.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61fWqE8jYLL._AC_SL1500_.jpg',
      specs: { RadiatorSize: '360mm (38mm Thick Radiator)', VrmFan: 'Dedicated 60mm VRM Cooling Fan on Pump Block', Fans: '3x P12 PWM PST A-RGB (200-2,000 RPM)', ContactFrame: 'Includes Intel LGA1700 Contact Frame', NoiseLevel: '0.3 Sone (Whisper Quiet)', MaxTdp: '320W+' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09VH1DKM5', defaultPrice: 109.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835186266', defaultPrice: 104.99 }
      ]
    },
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'Thermalright',
      modelName: 'Thermalright Peerless Assassin 120 SE Dual-Tower Air Cooler',
      partNumber: 'PA120-SE-BLACK',
      socket: 'LGA1700 / AM5 / AM4 / LGA1200',
      formFactor: 'Dual-Tower Air Cooler (155mm Height)',
      estimatedWattage: 6,
      basePrice: 34.90,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71W8Q8p+YQL._AC_SL1500_.jpg',
      specs: { Design: 'Dual Tower 6x 6mm AGHP Heatpipes', Fans: '2x TL-C12C-S 120mm PWM (1550 RPM)', NoiseLevel: '25.6 dB(A)', BasePlate: 'C1100 Pure Copper Nickel Plated', MaxTdp: '245W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09LGY38L4', defaultPrice: 34.90 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835608029', defaultPrice: 33.90 }
      ]
    },
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'Noctua',
      modelName: 'Noctua NH-D15 chromax.black Dual-Tower Air Cooler',
      partNumber: 'NH-D15-CH-BK',
      socket: 'LGA1700 / AM5 / AM4 / LGA1200',
      formFactor: 'Flagship Dual-Tower Air (165mm Height)',
      estimatedWattage: 8,
      basePrice: 119.95,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/71X8Y8W8kQL._AC_SL1500_.jpg',
      specs: { Design: 'Dual Tower 6-Heatpipe Nickel-Plated Copper', Fans: '2x NF-A15 HS-PWM 140mm (300-1500 RPM)', NoiseLevel: '24.6 dB(A) max (19.2 with L.N.A.)', Color: 'Stealth All-Black', MaxTdp: '260W+', Warranty: '6 Years Noctua Warranty' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B07Y87YHRH', defaultPrice: 119.95 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835608089', defaultPrice: 116.95 }
      ]
    },
    {
      categorySlug: 'cpu-cooler',
      manufacturer: 'DeepCool',
      modelName: 'DeepCool AK620 High-Performance Dual-Tower Cooler',
      partNumber: 'R-AK620-BKNNMT-G',
      socket: 'LGA1700 / AM5 / AM4 / LGA1200',
      formFactor: 'Dual-Tower Air (160mm Height)',
      estimatedWattage: 6,
      basePrice: 59.99,
      defaultImageUrl: 'https://m.media-amazon.com/images/I/61kM2T+T3LL._AC_SL1500_.jpg',
      specs: { Design: 'Dual Tower Matrix Fin Array 6x Heatpipes', Fans: '2x 120mm FDB PWM Fans (500-1850 RPM)', NoiseLevel: '28 dBA', MaxTdp: '260W' },
      stores: [
        { name: 'Amazon', url: 'https://www.amazon.com/dp/B09CSXS3X4', defaultPrice: 59.99 },
        { name: 'Newegg', url: 'https://www.newegg.com/p/N82E16835856200', defaultPrice: 56.99 }
      ]
    }
  ]
};

async function run() {
  const targetCategory = process.argv[2];

  if (targetCategory && targetCategory !== 'all') {
    if (!CATALOG_DATA[targetCategory]) {
      console.error(`Unknown category: ${targetCategory}. Available: ${Object.keys(CATALOG_DATA).join(', ')}`);
      process.exit(1);
    }
    await scrapeCategory(targetCategory, CATALOG_DATA[targetCategory]);
  } else {
    const categories = Object.keys(CATALOG_DATA);
    console.log(`\n================================================================`);
    console.log(`🔥 Starting Sequential Category Scrape across all ${categories.length} categories...`);
    console.log(`================================================================`);

    const allResults = [];
    const overallStart = Date.now();

    for (const cat of categories) {
      const catResults = await scrapeCategory(cat, CATALOG_DATA[cat]);
      allResults.push(...catResults);
    }

    const outDir = path.join(__dirname, 'output');
    if (!fs.existsSync(outDir)) fs.mkdirSync(outDir, { recursive: true });
    
    const aggregatedFile = path.join(outDir, 'all_hardware_live.json');
    fs.writeFileSync(aggregatedFile, JSON.stringify(allResults, null, 2), 'utf-8');

    const totalSeconds = ((Date.now() - overallStart) / 1000).toFixed(2);
    console.log(`\n🎉 COMPLETED ALL ${categories.length} CATEGORIES (${allResults.length} components) in ${totalSeconds}s!`);
    console.log(`📦 Master aggregated dataset saved to: ${aggregatedFile}`);
  }
}

run().catch(err => {
  console.error('Fatal Runner Error:', err);
  process.exit(1);
});
