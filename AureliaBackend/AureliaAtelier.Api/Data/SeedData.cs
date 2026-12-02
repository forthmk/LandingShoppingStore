// Seed data for the 12 catalog garments shown on the Aurelia Atelier storefront.
// Applied by the EF Core migration, so "dotnet ef database update" fills the tables.
// Keep the Ids fixed: EF compares them to decide what to insert, update or delete.
using AureliaAtelier.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AureliaAtelier.Api.Data
{
    public static class SeedData
    {
        private static readonly DateTime SeededAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static void Apply(ModelBuilder b)
        {
            b.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Women", SortOrder = 1 },
                new Department { Id = 2, Name = "Men", SortOrder = 2 },
                new Department { Id = 3, Name = "Children", SortOrder = 3 }
            );

            b.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Pants & Trousers", SortOrder = 1 },
                new Category { Id = 2, Name = "Tops & Shirts", SortOrder = 2 },
                new Category { Id = 3, Name = "Outerwear & Knitwear", SortOrder = 3 }
            );

            b.Entity<PromoCode>().HasData(
                new PromoCode
                {
                    Id = 1, Code = "AURELIA15", Description = "15% Atelier Privilege",
                    DiscountRate = 0.15m, IsActive = true, CreatedAt = SeededAt
                }
            );

            b.Entity<Product>().HasData(
                new Product
                {
                    Id = 1, Code = "aur-w-01", Sku = "AUR-W26-101", Title = "Silk-Blend Wide-Leg Tailored Trousers",
                    DepartmentId = 1, CategoryId = 1,
                    Price = 185m, OriginalPrice = 220m,
                    IsBestSeller = true, BestSellerRank = 1,
                    Rating = 4.9m, ReviewCount = 312,
                    Description = "Cut from fluid Italian silk-wool twill with deep architectural front pleats, a high-rise sculpted waistband, and an elongated full-length drape.",
                    Fabric = "68% Virgin Wool, 22% Mulberry Silk, 10% Viscose • 280 GSM",
                    Care = "Dry clean only. Steam lightly to restore architectural pleats.",
                    FitNote = "High-rise wide leg. Model is 5'10\" wearing size S.",
                    ImageUrl = "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 2, Code = "aur-w-02", Sku = "AUR-W26-104", Title = "Sculpted Double-Breasted Wool Blazer",
                    DepartmentId = 1, CategoryId = 3,
                    Price = 265m, OriginalPrice = null,
                    IsBestSeller = true, BestSellerRank = 2,
                    Rating = 4.9m, ReviewCount = 194,
                    Description = "Architectural tailoring meets effortless drape. Hand-finished double-faced virgin wool blazer with peak lapels, horn buttons, and full breathable cupro lining.",
                    Fabric = "85% Recycled Virgin Wool, 15% Polyamide • 360 GSM",
                    Care = "Professional dry clean only.",
                    FitNote = "Tailored shoulder with relaxed waist. True to size.",
                    ImageUrl = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 3, Code = "aur-w-03", Sku = "AUR-W26-108", Title = "Pleated European Flax Linen Culottes",
                    DepartmentId = 1, CategoryId = 1,
                    Price = 142m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.8m, ReviewCount = 148,
                    Description = "Enzyme-washed Belgian and French flax linen culottes featuring deep knife pleats, side seam pockets, and a clean flat-front waistband.",
                    Fabric = "100% Certified European Flax Linen • 195 GSM",
                    Care = "Machine wash cold gentle cycle. Line dry in shade.",
                    FitNote = "Cropped wide-leg culotte silhouette.",
                    ImageUrl = "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 4, Code = "aur-w-04", Sku = "AUR-W26-112", Title = "Cashmere-Silk Ribbed Turtleneck Knit",
                    DepartmentId = 1, CategoryId = 2,
                    Price = 158m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.9m, ReviewCount = 127,
                    Description = "Ultra-fine 16-gauge ribbed knit spun from Grade-A Inner Mongolian cashmere and mulberry silk for weightless warmth and clean layering.",
                    Fabric = "70% RWS Cashmere, 30% Mulberry Silk",
                    Care = "Hand wash cold with wool wash. Lay flat to dry.",
                    FitNote = "Contoured slim fit. Size up for a relaxed silhouette.",
                    ImageUrl = "https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 5, Code = "aur-m-01", Sku = "AUR-M26-201", Title = "Japanese Selvedge Pleated Tapered Chinos",
                    DepartmentId = 2, CategoryId = 1,
                    Price = 148m, OriginalPrice = 175m,
                    IsBestSeller = true, BestSellerRank = 3,
                    Rating = 4.9m, ReviewCount = 368,
                    Description = "Woven on vintage shuttle looms in Okayama, Japan. Compact organic cotton twill with single front pleats, gusseted mobility, and horn button closures.",
                    Fabric = "98% Japanese Organic Cotton, 2% Elastane • 315 GSM",
                    Care = "Machine wash cold inside out. Hang dry.",
                    FitNote = "Tailored athletic taper from knee to ankle. 31.5\" inseam.",
                    ImageUrl = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 6, Code = "aur-m-02", Sku = "AUR-M26-205", Title = "Structured Merino Wool Field Overshirt",
                    DepartmentId = 2, CategoryId = 3,
                    Price = 195m, OriginalPrice = null,
                    IsBestSeller = true, BestSellerRank = 4,
                    Rating = 4.9m, ReviewCount = 215,
                    Description = "Bridging tailored dress shirt and architectural jacket, crafted in heavyweight boiled merino wool with utility chest pockets and concealed snap placket.",
                    Fabric = "75% Extrafine Merino Wool, 25% Recycled Polyamide",
                    Care = "Dry clean or cold hand wash.",
                    FitNote = "Relaxed boxy overshirt silhouette.",
                    ImageUrl = "https://images.unsplash.com/photo-1617137968427-85924c800a22?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 7, Code = "aur-m-03", Sku = "AUR-M26-209", Title = "Relaxed Tropical Wool Drawstring Trousers",
                    DepartmentId = 2, CategoryId = 1,
                    Price = 168m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.8m, ReviewCount = 152,
                    Description = "Breathable high-twist Super 120s Australian merino wool trousers featuring a tailored front fly paired with an internal concealed drawstring waist.",
                    Fabric = "100% Super 120s Australian Merino Wool • 240 GSM",
                    Care = "Dry clean only.",
                    FitNote = "Relaxed straight leg with clean break.",
                    ImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 8, Code = "aur-m-04", Sku = "AUR-M26-214", Title = "Heavyweight 310GSM Supima Cotton Crew Tee",
                    DepartmentId = 2, CategoryId = 2,
                    Price = 64m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.9m, ReviewCount = 440,
                    Description = "Interlock-knit from extra-long-staple California Supima cotton for an opaque, architectural drape and a high-density ribbed collar that never loses shape.",
                    Fabric = "100% Supima® Cotton • 310 GSM",
                    Care = "Machine wash cold. Tumble dry low.",
                    FitNote = "Structured boxy fit.",
                    ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 9, Code = "aur-c-01", Sku = "AUR-C26-301", Title = "Organic Cotton Reinforced Cargo Joggers",
                    DepartmentId = 3, CategoryId = 1,
                    Price = 58m, OriginalPrice = 70m,
                    IsBestSeller = true, BestSellerRank = 5,
                    Rating = 4.9m, ReviewCount = 224,
                    Description = "Engineered for active play with double-layer articulated knee panels, low-profile bellows pockets, and ultra-soft GOTS certified organic cotton fleece.",
                    Fabric = "95% GOTS Organic Cotton, 5% Elastane • 340 GSM",
                    Care = "Machine wash warm. Tumble dry low.",
                    FitNote = "True to age with grow-with-me ribbed ankle cuffs.",
                    ImageUrl = "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 10, Code = "aur-c-02", Sku = "AUR-C26-305", Title = "Quilted Heritage Chore Jacket",
                    DepartmentId = 3, CategoryId = 3,
                    Price = 86m, OriginalPrice = null,
                    IsBestSeller = true, BestSellerRank = 6,
                    Rating = 4.9m, ReviewCount = 138,
                    Description = "Onion-quilted water-repellent shell lined in brushed organic cotton jersey, finished with corduroy collar trim, antique snaps, and an interior write-in name label.",
                    Fabric = "100% Recycled Polyamide Shell, GOTS Organic Cotton Lining",
                    Care = "Machine wash cold gentle cycle.",
                    FitNote = "Regular fit with room for knitwear underneath.",
                    ImageUrl = "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 11, Code = "aur-c-03", Sku = "AUR-C26-309", Title = "Soft Stretch Organic Twill Chino Pants",
                    DepartmentId = 3, CategoryId = 1,
                    Price = 54m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.8m, ReviewCount = 112,
                    Description = "Peached organic cotton twill trousers featuring an easy pull-on elastic waist with internal button adjusters for a customizable, sibling-ready fit.",
                    Fabric = "98% Organic Cotton Twill, 2% Elastane • 260 GSM",
                    Care = "Machine wash cold inside out.",
                    FitNote = "Relaxed straight leg with adjustable waist.",
                    ImageUrl = "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                },
                new Product
                {
                    Id = 12, Code = "aur-c-04", Sku = "AUR-C26-312", Title = "Breton Striped French Terry Pullover",
                    DepartmentId = 3, CategoryId = 2,
                    Price = 48m, OriginalPrice = null,
                    IsBestSeller = false, BestSellerRank = null,
                    Rating = 4.9m, ReviewCount = 165,
                    Description = "Yarn-dyed maritime stripes knitted on breathable loopback organic French terry. Pre-washed for immediate softness and lasting shape retention.",
                    Fabric = "100% GOTS Organic Loopback Cotton • 360 GSM",
                    Care = "Machine wash cold. Tumble dry low.",
                    FitNote = "Relaxed everyday fit.",
                    ImageUrl = "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85",
                    HoverImageUrl = "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85",
                    IsActive = true, CreatedAt = SeededAt, UpdatedAt = SeededAt
                }
            );

            b.Entity<ProductColor>().HasData(
                new ProductColor { Id = 1, ProductId = 1, Name = "Champagne Sand", Hex = "#D6C7B2", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 2, ProductId = 1, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 3, ProductId = 1, Name = "Espresso Bark", Hex = "#4A3728", SortOrder = 2, ImageUrl = "https://images.unsplash.com/photo-1582418702059-97ebafb35d09?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 4, ProductId = 2, Name = "Warm Oatmeal", Hex = "#E5DEC9", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 5, ProductId = 2, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 6, ProductId = 3, Name = "Warm Alabaster", Hex = "#F3EFEA", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 7, ProductId = 3, Name = "Sage Olive", Hex = "#6B705C", SortOrder = 1, ImageUrl = null },
                new ProductColor { Id = 8, ProductId = 3, Name = "Terracotta Clay", Hex = "#B5654D", SortOrder = 2, ImageUrl = null },
                new ProductColor { Id = 9, ProductId = 4, Name = "Ivory Chalk", Hex = "#FAF9F6", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 10, ProductId = 4, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 1, ImageUrl = null },
                new ProductColor { Id = 11, ProductId = 4, Name = "Champagne Gold", Hex = "#C8A97E", SortOrder = 2, ImageUrl = null },
                new ProductColor { Id = 12, ProductId = 5, Name = "Desert Khaki", Hex = "#C3B091", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 13, ProductId = 5, Name = "Midnight Navy", Hex = "#1E293B", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 14, ProductId = 5, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 2, ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 15, ProductId = 6, Name = "Forest Moss", Hex = "#3A4F41", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1617137968427-85924c800a22?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 16, ProductId = 6, Name = "Charcoal Marl", Hex = "#27272A", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 17, ProductId = 7, Name = "Slate Anthracite", Hex = "#374151", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 18, ProductId = 7, Name = "Deep Navy", Hex = "#0F172A", SortOrder = 1, ImageUrl = null },
                new ProductColor { Id = 19, ProductId = 7, Name = "Warm Taupe", Hex = "#8B7D6B", SortOrder = 2, ImageUrl = null },
                new ProductColor { Id = 20, ProductId = 8, Name = "Warm Alabaster", Hex = "#FAF9F6", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 21, ProductId = 8, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 1, ImageUrl = null },
                new ProductColor { Id = 22, ProductId = 8, Name = "Champagne Sand", Hex = "#C8A97E", SortOrder = 2, ImageUrl = null },
                new ProductColor { Id = 23, ProductId = 9, Name = "Canyon Clay", Hex = "#B86B4B", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 24, ProductId = 9, Name = "Olive Leaf", Hex = "#556B2F", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 25, ProductId = 9, Name = "Obsidian Ink", Hex = "#141414", SortOrder = 2, ImageUrl = "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 26, ProductId = 10, Name = "Midnight Navy", Hex = "#1E293B", SortOrder = 0, ImageUrl = "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 27, ProductId = 10, Name = "Warm Buttercream", Hex = "#EADBC8", SortOrder = 1, ImageUrl = "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85" },
                new ProductColor { Id = 28, ProductId = 11, Name = "Warm Khaki", Hex = "#C8B598", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 29, ProductId = 11, Name = "Classic Navy", Hex = "#1D3557", SortOrder = 1, ImageUrl = null },
                new ProductColor { Id = 30, ProductId = 11, Name = "Sage Mist", Hex = "#84A59D", SortOrder = 2, ImageUrl = null },
                new ProductColor { Id = 31, ProductId = 12, Name = "Alabaster / Navy", Hex = "#2B3A4A", SortOrder = 0, ImageUrl = null },
                new ProductColor { Id = 32, ProductId = 12, Name = "Alabaster / Clay", Hex = "#C06C54", SortOrder = 1, ImageUrl = null }
            );

            b.Entity<ProductSize>().HasData(
                new ProductSize { Id = 1, ProductId = 1, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 2, ProductId = 1, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 3, ProductId = 1, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 4, ProductId = 1, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 5, ProductId = 1, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 6, ProductId = 2, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 7, ProductId = 2, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 8, ProductId = 2, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 9, ProductId = 2, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 10, ProductId = 2, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 11, ProductId = 3, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 12, ProductId = 3, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 13, ProductId = 3, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 14, ProductId = 3, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 15, ProductId = 3, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 16, ProductId = 4, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 17, ProductId = 4, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 18, ProductId = 4, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 19, ProductId = 4, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 20, ProductId = 4, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 21, ProductId = 5, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 22, ProductId = 5, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 23, ProductId = 5, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 24, ProductId = 5, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 25, ProductId = 5, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 26, ProductId = 6, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 27, ProductId = 6, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 28, ProductId = 6, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 29, ProductId = 6, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 30, ProductId = 6, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 31, ProductId = 7, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 32, ProductId = 7, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 33, ProductId = 7, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 34, ProductId = 7, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 35, ProductId = 7, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 36, ProductId = 8, Label = "XS", SortOrder = 0 },
                new ProductSize { Id = 37, ProductId = 8, Label = "S", SortOrder = 1 },
                new ProductSize { Id = 38, ProductId = 8, Label = "M", SortOrder = 2 },
                new ProductSize { Id = 39, ProductId = 8, Label = "L", SortOrder = 3 },
                new ProductSize { Id = 40, ProductId = 8, Label = "XL", SortOrder = 4 },
                new ProductSize { Id = 41, ProductId = 9, Label = "4Y", SortOrder = 0 },
                new ProductSize { Id = 42, ProductId = 9, Label = "6Y", SortOrder = 1 },
                new ProductSize { Id = 43, ProductId = 9, Label = "8Y", SortOrder = 2 },
                new ProductSize { Id = 44, ProductId = 9, Label = "10Y", SortOrder = 3 },
                new ProductSize { Id = 45, ProductId = 9, Label = "12Y", SortOrder = 4 },
                new ProductSize { Id = 46, ProductId = 10, Label = "4Y", SortOrder = 0 },
                new ProductSize { Id = 47, ProductId = 10, Label = "6Y", SortOrder = 1 },
                new ProductSize { Id = 48, ProductId = 10, Label = "8Y", SortOrder = 2 },
                new ProductSize { Id = 49, ProductId = 10, Label = "10Y", SortOrder = 3 },
                new ProductSize { Id = 50, ProductId = 10, Label = "12Y", SortOrder = 4 },
                new ProductSize { Id = 51, ProductId = 11, Label = "4Y", SortOrder = 0 },
                new ProductSize { Id = 52, ProductId = 11, Label = "6Y", SortOrder = 1 },
                new ProductSize { Id = 53, ProductId = 11, Label = "8Y", SortOrder = 2 },
                new ProductSize { Id = 54, ProductId = 11, Label = "10Y", SortOrder = 3 },
                new ProductSize { Id = 55, ProductId = 11, Label = "12Y", SortOrder = 4 },
                new ProductSize { Id = 56, ProductId = 12, Label = "4Y", SortOrder = 0 },
                new ProductSize { Id = 57, ProductId = 12, Label = "6Y", SortOrder = 1 },
                new ProductSize { Id = 58, ProductId = 12, Label = "8Y", SortOrder = 2 },
                new ProductSize { Id = 59, ProductId = 12, Label = "10Y", SortOrder = 3 },
                new ProductSize { Id = 60, ProductId = 12, Label = "12Y", SortOrder = 4 }
            );
        }
    }
}
