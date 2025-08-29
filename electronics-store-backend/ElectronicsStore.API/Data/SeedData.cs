using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ElectronicsStore.API.Models;

namespace ElectronicsStore.API.Data;

public static class SeedData
{
    public static async Task Initialize(
        ApplicationDbContext context, 
        UserManager<ApplicationUser> userManager, 
        RoleManager<IdentityRole<int>> roleManager)
    {
        try
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed roles
            await SeedRoles(roleManager);

            // Seed admin user
            await SeedAdminUser(userManager);

            // Seed categories
            await SeedCategories(context);

            // Seed brands
            await SeedBrands(context);

            // Seed products
            await SeedProducts(context);

            // Seed app settings
            await SeedAppSettings(context);

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while seeding the database", ex);
        }
    }

    private static async Task SeedRoles(RoleManager<IdentityRole<int>> roleManager)
    {
        var roles = new[] { "Admin", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int> { Name = role });
            }
        }
    }

    private static async Task SeedAdminUser(UserManager<ApplicationUser> userManager)
    {
        var adminEmail = "admin@electrostore.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true,
                EmailVerified = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }

    private static async Task SeedCategories(ApplicationDbContext context)
    {
        if (!await context.Categories.AnyAsync())
        {
            var categories = new[]
            {
                new Category
                {
                    Name = "Smartphones",
                    Description = "Latest smartphones and mobile devices",
                    Slug = "smartphones",
                    IsActive = true,
                    SortOrder = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Laptops",
                    Description = "Gaming and productivity laptops",
                    Slug = "laptops",
                    IsActive = true,
                    SortOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Tablets",
                    Description = "iPads and Android tablets",
                    Slug = "tablets",
                    IsActive = true,
                    SortOrder = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Headphones",
                    Description = "Wireless and wired headphones",
                    Slug = "headphones",
                    IsActive = true,
                    SortOrder = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Category
                {
                    Name = "Smart Watches",
                    Description = "Fitness and smartwatches",
                    Slug = "smart-watches",
                    IsActive = true,
                    SortOrder = 5,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            await context.Categories.AddRangeAsync(categories);
        }
    }

    private static async Task SeedBrands(ApplicationDbContext context)
    {
        if (!await context.Brands.AnyAsync())
        {
            var brands = new[]
            {
                new Brand
                {
                    Name = "Apple",
                    Description = "Premium technology products",
                    Slug = "apple",
                    IsActive = true,
                    SortOrder = 1,
                    WebsiteUrl = "https://www.apple.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Brand
                {
                    Name = "Samsung",
                    Description = "Innovative electronics and mobile devices",
                    Slug = "samsung",
                    IsActive = true,
                    SortOrder = 2,
                    WebsiteUrl = "https://www.samsung.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Brand
                {
                    Name = "OnePlus",
                    Description = "Premium Android smartphones",
                    Slug = "oneplus",
                    IsActive = true,
                    SortOrder = 3,
                    WebsiteUrl = "https://www.oneplus.in",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Brand
                {
                    Name = "Sony",
                    Description = "Entertainment and electronics",
                    Slug = "sony",
                    IsActive = true,
                    SortOrder = 4,
                    WebsiteUrl = "https://www.sony.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Brand
                {
                    Name = "Dell",
                    Description = "Computers and technology solutions",
                    Slug = "dell",
                    IsActive = true,
                    SortOrder = 5,
                    WebsiteUrl = "https://www.dell.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            await context.Brands.AddRangeAsync(brands);
        }
    }

    private static async Task SeedProducts(ApplicationDbContext context)
    {
        if (!await context.Products.AnyAsync())
        {
            var products = new[]
            {
                new Product
                {
                    Name = "iPhone 15 Pro Max",
                    SKU = "IPH15PM128GB",
                    Description = "Latest iPhone with advanced camera system and A17 Pro chip",
                    DetailedDescription = "The iPhone 15 Pro Max features the powerful A17 Pro chip, advanced camera system with 48MP main camera, and premium titanium design.",
                    Price = 159900,
                    SalePrice = 149900,
                    Stock = 25,
                    LowStockThreshold = 10,
                    CategoryId = 1, // Smartphones
                    BrandId = 1, // Apple
                    IsActive = true,
                    IsFeatured = true,
                    Weight = 221,
                    Length = 159.9m,
                    Width = 76.7m,
                    Height = 8.25m,
                    SeoTitle = "iPhone 15 Pro Max - Buy Latest Apple Smartphone",
                    SeoDescription = "Get the iPhone 15 Pro Max with advanced features, best price in India",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    SKU = "SAMS24U256GB",
                    Description = "Premium Android smartphone with S Pen and incredible camera",
                    DetailedDescription = "Galaxy S24 Ultra with built-in S Pen, 200MP camera, and AI-powered features for ultimate productivity.",
                    Price = 134999,
                    Stock = 15,
                    LowStockThreshold = 10,
                    CategoryId = 1, // Smartphones
                    BrandId = 2, // Samsung
                    IsActive = true,
                    IsFeatured = true,
                    Weight = 232,
                    Length = 162.3m,
                    Width = 79.0m,
                    Height = 8.6m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "MacBook Pro 14-inch M3",
                    SKU = "MBP14M3512GB",
                    Description = "Professional laptop with M3 chip for ultimate performance",
                    DetailedDescription = "MacBook Pro with M3 chip delivers exceptional performance for professional workflows, creative projects, and demanding tasks.",
                    Price = 199900,
                    Stock = 10,
                    LowStockThreshold = 5,
                    CategoryId = 2, // Laptops
                    BrandId = 1, // Apple
                    IsActive = true,
                    IsFeatured = false,
                    Weight = 1600,
                    Length = 312.6m,
                    Width = 221.2m,
                    Height = 15.5m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "OnePlus 12",
                    SKU = "OP12256GB",
                    Description = "Flagship Android smartphone with Snapdragon 8 Gen 3",
                    DetailedDescription = "OnePlus 12 features Snapdragon 8 Gen 3, 50MP triple camera system, and 100W fast charging for flagship performance.",
                    Price = 69999,
                    SalePrice = 64999,
                    Stock = 20,
                    LowStockThreshold = 15,
                    CategoryId = 1, // Smartphones
                    BrandId = 3, // OnePlus
                    IsActive = true,
                    IsFeatured = true,
                    Weight = 220,
                    Length = 164.3m,
                    Width = 75.8m,
                    Height = 9.15m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "iPad Air M2",
                    SKU = "IPADAIRM2128GB",
                    Description = "Powerful tablet with M2 chip and versatile design",
                    DetailedDescription = "iPad Air with M2 chip offers incredible performance in a lightweight design, perfect for creativity and productivity.",
                    Price = 62900,
                    Stock = 18,
                    LowStockThreshold = 8,
                    CategoryId = 3, // Tablets
                    BrandId = 1, // Apple
                    IsActive = true,
                    IsFeatured = false,
                    Weight = 462,
                    Length = 247.6m,
                    Width = 178.5m,
                    Height = 6.1m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            // Add product images
            var productImages = new[]
            {
                new ProductImage { ProductId = 1, ImageUrl = "/images/iphone15promax.jpg", IsPrimary = true, SortOrder = 1 },
                new ProductImage { ProductId = 2, ImageUrl = "/images/galaxys24ultra.jpg", IsPrimary = true, SortOrder = 1 },
                new ProductImage { ProductId = 3, ImageUrl = "/images/macbookpro14.jpg", IsPrimary = true, SortOrder = 1 },
                new ProductImage { ProductId = 4, ImageUrl = "/images/oneplus12.jpg", IsPrimary = true, SortOrder = 1 },
                new ProductImage { ProductId = 5, ImageUrl = "/images/ipadair.jpg", IsPrimary = true, SortOrder = 1 }
            };

            await context.ProductImages.AddRangeAsync(productImages);

            // Add product specifications
            var specifications = new[]
            {
                // iPhone 15 Pro Max specs
                new ProductSpecification { ProductId = 1, Name = "Display", Value = "6.7-inch Super Retina XDR", SortOrder = 1 },
                new ProductSpecification { ProductId = 1, Name = "Storage", Value = "128GB", SortOrder = 2 },
                new ProductSpecification { ProductId = 1, Name = "Camera", Value = "48MP Main, 12MP Ultra Wide", SortOrder = 3 },
                new ProductSpecification { ProductId = 1, Name = "Battery", Value = "4441 mAh", SortOrder = 4 },
                new ProductSpecification { ProductId = 1, Name = "OS", Value = "iOS 17", SortOrder = 5 },

                // Galaxy S24 Ultra specs
                new ProductSpecification { ProductId = 2, Name = "Display", Value = "6.8-inch Dynamic AMOLED 2X", SortOrder = 1 },
                new ProductSpecification { ProductId = 2, Name = "Storage", Value = "256GB", SortOrder = 2 },
                new ProductSpecification { ProductId = 2, Name = "Camera", Value = "200MP Main, 50MP Periscope Telephoto", SortOrder = 3 },
                new ProductSpecification { ProductId = 2, Name = "Battery", Value = "5000 mAh", SortOrder = 4 },
                new ProductSpecification { ProductId = 2, Name = "OS", Value = "Android 14", SortOrder = 5 }
            };

            await context.ProductSpecifications.AddRangeAsync(specifications);

            // Add product tags
            var tags = new[]
            {
                new ProductTag { ProductId = 1, TagName = "smartphone" },
                new ProductTag { ProductId = 1, TagName = "apple" },
                new ProductTag { ProductId = 1, TagName = "premium" },
                new ProductTag { ProductId = 1, TagName = "latest" },
                new ProductTag { ProductId = 2, TagName = "smartphone" },
                new ProductTag { ProductId = 2, TagName = "samsung" },
                new ProductTag { ProductId = 2, TagName = "android" },
                new ProductTag { ProductId = 2, TagName = "s-pen" }
            };

            await context.ProductTags.AddRangeAsync(tags);
        }
    }

    private static async Task SeedAppSettings(ApplicationDbContext context)
    {
        if (!await context.AppSettings.AnyAsync())
        {
            var settings = new[]
            {
                new AppSettings
                {
                    Key = "SiteName",
                    Value = "ElectroStore",
                    Description = "Website name",
                    Category = "General",
                    IsPublic = true
                },
                new AppSettings
                {
                    Key = "Currency",
                    Value = "INR",
                    Description = "Default currency",
                    Category = "General",
                    IsPublic = true
                },
                new AppSettings
                {
                    Key = "CurrencySymbol",
                    Value = "₹",
                    Description = "Currency symbol",
                    Category = "General",
                    IsPublic = true
                },
                new AppSettings
                {
                    Key = "FreeShippingThreshold",
                    Value = "2500",
                    Description = "Free shipping minimum order amount",
                    Category = "Shipping",
                    IsPublic = true
                },
                new AppSettings
                {
                    Key = "DefaultShippingCost",
                    Value = "99",
                    Description = "Default shipping cost",
                    Category = "Shipping",
                    IsPublic = true
                },
                new AppSettings
                {
                    Key = "TaxRate",
                    Value = "18",
                    Description = "GST tax rate percentage",
                    Category = "Tax",
                    IsPublic = false
                }
            };

            await context.AppSettings.AddRangeAsync(settings);
        }
    }
}