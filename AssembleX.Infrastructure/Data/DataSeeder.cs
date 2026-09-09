using System.Text.Json;
using AssembleX.Core.Entities;
using AssembleX.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssembleX.Infrastructure.Data
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;

        public DataSeeder(
            ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();

            await SeedRolesAndUsersAsync();
            await SeedCatalogFromJsonAsync();
            await SeedSampleBuildsAndReviewsAsync();
        }

        private async Task SeedRolesAndUsersAsync()
        {
            string[] roles = { "Admin", "Staff", "Customer" };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@admin.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(adminUser, "123456");
                if (result.Succeeded) await _userManager.AddToRoleAsync(adminUser, "Admin");
            }

            var staffEmail = "staff@staff.com";
            var staffUser = await _userManager.FindByEmailAsync(staffEmail);
            if (staffUser == null)
            {
                staffUser = new IdentityUser { UserName = staffEmail, Email = staffEmail, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(staffUser, "123456");
                if (result.Succeeded) await _userManager.AddToRoleAsync(staffUser, "Staff");
            }

            var userEmail = "user@user.com";
            var customerUser = await _userManager.FindByEmailAsync(userEmail);
            if (customerUser == null)
            {
                customerUser = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(customerUser, "123456");
                if (result.Succeeded) await _userManager.AddToRoleAsync(customerUser, "Customer");
            }
        }

        public async Task ResetAndSeedAsync()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();
            await SeedRolesAndUsersAsync();
            await SeedCatalogFromJsonAsync();
            await SeedSampleBuildsAndReviewsAsync();
        }

        private async Task SeedCatalogFromJsonAsync()
        {
            // Find hardware_catalog.json
            var candidatePaths = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "hardware_catalog.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Data", "hardware_catalog.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "AssembleX.Infrastructure", "Data", "hardware_catalog.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "scripts", "scraper", "hardware_catalog.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hardware_catalog.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "hardware_catalog.json")
            };

            var jsonPath = candidatePaths.FirstOrDefault(File.Exists);
            if (jsonPath == null)
            {
                return;
            }

            var json = await File.ReadAllTextAsync(jsonPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // 1. Seed / Update Categories
            if (root.TryGetProperty("categories", out var catsElement))
            {
                var existingCats = await _context.Categories.ToDictionaryAsync(c => c.Slug.ToLowerInvariant());
                foreach (var c in catsElement.EnumerateArray())
                {
                    var slug = c.GetProperty("slug").GetString()?.ToLowerInvariant() ?? "";
                    if (string.IsNullOrEmpty(slug)) continue;

                    if (!existingCats.TryGetValue(slug, out var cat))
                    {
                        cat = new Category
                        {
                            Name = c.GetProperty("name").GetString() ?? "",
                            Slug = c.GetProperty("slug").GetString() ?? "",
                            IconClass = c.GetProperty("iconClass").GetString() ?? "bi-gear",
                            Description = c.GetProperty("description").GetString() ?? "",
                            DisplayOrder = c.GetProperty("displayOrder").GetInt32()
                        };
                        await _context.Categories.AddAsync(cat);
                    }
                    else
                    {
                        cat.Name = c.GetProperty("name").GetString() ?? cat.Name;
                        cat.IconClass = c.GetProperty("iconClass").GetString() ?? cat.IconClass;
                        cat.Description = c.GetProperty("description").GetString() ?? cat.Description;
                        cat.DisplayOrder = c.GetProperty("displayOrder").GetInt32();
                    }
                }
                await _context.SaveChangesAsync();
            }

            // 2. Seed / Update Manufacturers
            if (root.TryGetProperty("manufacturers", out var mfgsElement))
            {
                var existingMfgs = await _context.Manufacturers.ToDictionaryAsync(m => m.Slug.ToLowerInvariant());
                foreach (var m in mfgsElement.EnumerateArray())
                {
                    var slug = m.GetProperty("slug").GetString()?.ToLowerInvariant() ?? "";
                    if (string.IsNullOrEmpty(slug)) continue;

                    if (!existingMfgs.TryGetValue(slug, out var mfg))
                    {
                        mfg = new Manufacturer
                        {
                            Name = m.GetProperty("name").GetString() ?? "",
                            Slug = m.GetProperty("slug").GetString() ?? "",
                            WebsiteUrl = m.GetProperty("websiteUrl").GetString() ?? "",
                            LogoUrl = m.GetProperty("logoUrl").GetString() ?? "",
                            Country = m.GetProperty("country").GetString() ?? ""
                        };
                        await _context.Manufacturers.AddAsync(mfg);
                    }
                    else
                    {
                        mfg.Name = m.GetProperty("name").GetString() ?? mfg.Name;
                        mfg.WebsiteUrl = m.GetProperty("websiteUrl").GetString() ?? mfg.WebsiteUrl;
                        mfg.LogoUrl = m.GetProperty("logoUrl").GetString() ?? mfg.LogoUrl;
                        mfg.Country = m.GetProperty("country").GetString() ?? mfg.Country;
                    }
                }
                await _context.SaveChangesAsync();
            }

            var catMap = await _context.Categories.ToDictionaryAsync(c => c.Slug.ToLowerInvariant(), c => c.Id);
            var mfgMap = await _context.Manufacturers.ToDictionaryAsync(m => m.Slug.ToLowerInvariant(), m => m.Id);
            var existingComps = await _context.Components
                .Include(c => c.RetailerListings)
                .ToDictionaryAsync(c => c.ModelName.Trim().ToLowerInvariant());

            // 3. Seed / Synchronize Components & Verified Retailer Listings
            if (root.TryGetProperty("components", out var compsElement))
            {
                foreach (var compJson in compsElement.EnumerateArray())
                {
                    var catSlug = compJson.GetProperty("categorySlug").GetString()?.ToLowerInvariant() ?? "";
                    var mfgSlug = compJson.GetProperty("manufacturerSlug").GetString()?.ToLowerInvariant() ?? "";

                    if (!catMap.ContainsKey(catSlug) || !mfgMap.ContainsKey(mfgSlug)) continue;

                    var modelName = compJson.GetProperty("modelName").GetString() ?? "";
                    var modelKey = modelName.Trim().ToLowerInvariant();
                    var specsJson = compJson.TryGetProperty("specifications", out var specProp) ? specProp.GetRawText() : null;

                    Component comp;
                    if (existingComps.TryGetValue(modelKey, out var existingComp))
                    {
                        comp = existingComp;
                        comp.CategoryId = catMap[catSlug];
                        comp.ManufacturerId = mfgMap[mfgSlug];
                        comp.PartNumber = compJson.TryGetProperty("partNumber", out var pn) ? pn.GetString() : comp.PartNumber;
                        comp.BasePrice = compJson.TryGetProperty("basePrice", out var bp) ? bp.GetDecimal() : comp.BasePrice;
                        comp.EstimatedWattage = compJson.TryGetProperty("estimatedWattage", out var ew) ? ew.GetInt32() : comp.EstimatedWattage;
                        comp.Socket = compJson.TryGetProperty("socket", out var sk) ? sk.GetString() : comp.Socket;
                        comp.FormFactor = compJson.TryGetProperty("formFactor", out var ff) ? ff.GetString() : comp.FormFactor;
                        comp.ImageUrl = compJson.TryGetProperty("imageUrl", out var img) ? img.GetString() : comp.ImageUrl;
                        comp.SpecificationsJson = specsJson ?? comp.SpecificationsJson;
                        comp.IsActive = true;
                    }
                    else
                    {
                        comp = new Component
                        {
                            CategoryId = catMap[catSlug],
                            ManufacturerId = mfgMap[mfgSlug],
                            ModelName = modelName,
                            PartNumber = compJson.TryGetProperty("partNumber", out var pn) ? pn.GetString() : null,
                            BasePrice = compJson.TryGetProperty("basePrice", out var bp) ? bp.GetDecimal() : 0,
                            EstimatedWattage = compJson.TryGetProperty("estimatedWattage", out var ew) ? ew.GetInt32() : 0,
                            Socket = compJson.TryGetProperty("socket", out var sk) ? sk.GetString() : null,
                            FormFactor = compJson.TryGetProperty("formFactor", out var ff) ? ff.GetString() : null,
                            ImageUrl = compJson.TryGetProperty("imageUrl", out var img) ? img.GetString() : null,
                            SpecificationsJson = specsJson,
                            IsActive = true
                        };
                        await _context.Components.AddAsync(comp);
                        await _context.SaveChangesAsync();
                        existingComps[modelKey] = comp;
                    }

                    // Synchronize verified retailer listings
                    if (compJson.TryGetProperty("retailerListings", out var listingsElement))
                    {
                        if (comp.RetailerListings != null && comp.RetailerListings.Any())
                        {
                            _context.RetailerListings.RemoveRange(comp.RetailerListings);
                        }

                        var listings = new List<RetailerListing>();
                        foreach (var lst in listingsElement.EnumerateArray())
                        {
                            var productUrl = lst.GetProperty("productUrl").GetString() ?? "";
                            if (!string.IsNullOrEmpty(productUrl))
                            {
                                listings.Add(new RetailerListing
                                {
                                    ComponentId = comp.Id,
                                    RetailerName = lst.GetProperty("retailerName").GetString() ?? "Retailer",
                                    ProductUrl = productUrl,
                                    CurrentPrice = lst.TryGetProperty("currentPrice", out var cp) && cp.ValueKind == JsonValueKind.Number ? cp.GetDecimal() : comp.BasePrice,
                                    IsInStock = lst.TryGetProperty("isInStock", out var stk) && stk.GetBoolean(),
                                    LastCheckedUtc = DateTime.UtcNow
                                });
                            }
                        }
                        if (listings.Any())
                        {
                            await _context.RetailerListings.AddRangeAsync(listings);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedSampleBuildsAndReviewsAsync()
        {
            if (await _context.PcBuilds.AnyAsync())
            {
                return;
            }

            var customer = await _userManager.FindByEmailAsync("user@user.com");
            var admin = await _userManager.FindByEmailAsync("admin@admin.com");
            var comps = await _context.Components.ToListAsync();
            var compMap = comps.ToDictionary(c => c.ModelName, c => c);

            if (compMap.ContainsKey("AMD Ryzen 7 7800X3D") && compMap.ContainsKey("NVIDIA GeForce RTX 4080 SUPER 16GB"))
            {
                var rig4k = new PcBuild
                {
                    UserId = customer?.Id,
                    UserDisplayName = "Alex (Pro Builder)",
                    BuildName = "Ultimate 4K RTX 4080 SUPER Gaming Rig",
                    Description = "Top-tier enthusiast build powered by the Ryzen 7 7800X3D and RTX 4080 SUPER. Built for high-refresh 4K gaming.",
                    ShareCode = "BX-9941A2",
                    IsPublic = true,
                    EstimatedPerformanceTier = PerformanceTier.Enthusiast,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
                    UpdatedAtUtc = DateTime.UtcNow.AddDays(-5)
                };

                var items4k = new List<BuildItem>
                {
                    new BuildItem { PcBuild = rig4k, Component = compMap["AMD Ryzen 7 7800X3D"], SlotType = ComponentSlotType.Cpu, Quantity = 1, UnitPriceAtAddition = compMap["AMD Ryzen 7 7800X3D"].BasePrice },
                    new BuildItem { PcBuild = rig4k, Component = compMap["NVIDIA GeForce RTX 4080 SUPER 16GB"], SlotType = ComponentSlotType.Gpu, Quantity = 1, UnitPriceAtAddition = compMap["NVIDIA GeForce RTX 4080 SUPER 16GB"].BasePrice }
                };

                rig4k.TotalPrice = items4k.Sum(i => i.UnitPriceAtAddition * i.Quantity);
                rig4k.TotalWattage = items4k.Sum(i => i.Component.EstimatedWattage);
                rig4k.BuildItems = items4k;

                await _context.PcBuilds.AddAsync(rig4k);
                await _context.SaveChangesAsync();
            }
        }
    }
}
