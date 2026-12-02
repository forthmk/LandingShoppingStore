using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AureliaAtelier.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialStoreSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CartToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DeliverySpeed = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DeliveryLabel = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaymentLabel = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PromoCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ShippingCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromoCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DiscountRate = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsBestSeller = table.Column<bool>(type: "bit", nullable: false),
                    BestSellerRank = table.Column<int>(type: "int", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Fabric = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Care = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FitNote = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HoverImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartToken = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PromoCodeId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_PromoCodes_PromoCodeId",
                        column: x => x.PromoCodeId,
                        principalTable: "PromoCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ColorName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Size = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductColors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Hex = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductColors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductColors_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSizes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSizes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSizes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WishlistItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitorToken = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishlistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WishlistItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductColorId = table.Column<int>(type: "int", nullable: false),
                    ProductSizeId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_ProductColors_ProductColorId",
                        column: x => x.ProductColorId,
                        principalTable: "ProductColors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CartItems_ProductSizes_ProductSizeId",
                        column: x => x.ProductSizeId,
                        principalTable: "ProductSizes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Pants & Trousers", 1 },
                    { 2, "Tops & Shirts", 2 },
                    { 3, "Outerwear & Knitwear", 3 }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Women", 1 },
                    { 2, "Men", 2 },
                    { 3, "Children", 3 }
                });

            migrationBuilder.InsertData(
                table: "PromoCodes",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "DiscountRate", "IsActive", "ValidFrom", "ValidUntil" },
                values: new object[] { 1, "AURELIA15", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "15% Atelier Privilege", 0.15m, true, null, null });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BestSellerRank", "Care", "CategoryId", "Code", "CreatedAt", "DepartmentId", "Description", "Fabric", "FitNote", "HoverImageUrl", "ImageUrl", "IsActive", "IsBestSeller", "OriginalPrice", "Price", "Rating", "ReviewCount", "Sku", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, "Dry clean only. Steam lightly to restore architectural pleats.", 1, "aur-w-01", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Cut from fluid Italian silk-wool twill with deep architectural front pleats, a high-rise sculpted waistband, and an elongated full-length drape.", "68% Virgin Wool, 22% Mulberry Silk, 10% Viscose • 280 GSM", "High-rise wide leg. Model is 5'10\" wearing size S.", "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85", true, true, 220m, 185m, 4.9m, 312, "AUR-W26-101", "Silk-Blend Wide-Leg Tailored Trousers", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 2, "Professional dry clean only.", 3, "aur-w-02", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Architectural tailoring meets effortless drape. Hand-finished double-faced virgin wool blazer with peak lapels, horn buttons, and full breathable cupro lining.", "85% Recycled Virgin Wool, 15% Polyamide • 360 GSM", "Tailored shoulder with relaxed waist. True to size.", "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=900&q=85", true, true, null, 265m, 4.9m, 194, "AUR-W26-104", "Sculpted Double-Breasted Wool Blazer", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, null, "Machine wash cold gentle cycle. Line dry in shade.", 1, "aur-w-03", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Enzyme-washed Belgian and French flax linen culottes featuring deep knife pleats, side seam pockets, and a clean flat-front waistband.", "100% Certified European Flax Linen • 195 GSM", "Cropped wide-leg culotte silhouette.", "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85", true, false, null, 142m, 4.8m, 148, "AUR-W26-108", "Pleated European Flax Linen Culottes", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, null, "Hand wash cold with wool wash. Lay flat to dry.", 2, "aur-w-04", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Ultra-fine 16-gauge ribbed knit spun from Grade-A Inner Mongolian cashmere and mulberry silk for weightless warmth and clean layering.", "70% RWS Cashmere, 30% Mulberry Silk", "Contoured slim fit. Size up for a relaxed silhouette.", "https://images.unsplash.com/photo-1576566588028-4147f3842f27?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=900&q=85", true, false, null, 158m, 4.9m, 127, "AUR-W26-112", "Cashmere-Silk Ribbed Turtleneck Knit", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 3, "Machine wash cold inside out. Hang dry.", 1, "aur-m-01", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Woven on vintage shuttle looms in Okayama, Japan. Compact organic cotton twill with single front pleats, gusseted mobility, and horn button closures.", "98% Japanese Organic Cotton, 2% Elastane • 315 GSM", "Tailored athletic taper from knee to ankle. 31.5\" inseam.", "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85", true, true, 175m, 148m, 4.9m, 368, "AUR-M26-201", "Japanese Selvedge Pleated Tapered Chinos", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 4, "Dry clean or cold hand wash.", 3, "aur-m-02", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Bridging tailored dress shirt and architectural jacket, crafted in heavyweight boiled merino wool with utility chest pockets and concealed snap placket.", "75% Extrafine Merino Wool, 25% Recycled Polyamide", "Relaxed boxy overshirt silhouette.", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1617137968427-85924c800a22?auto=format&fit=crop&w=900&q=85", true, true, null, 195m, 4.9m, 215, "AUR-M26-205", "Structured Merino Wool Field Overshirt", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, null, "Dry clean only.", 1, "aur-m-03", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Breathable high-twist Super 120s Australian merino wool trousers featuring a tailored front fly paired with an internal concealed drawstring waist.", "100% Super 120s Australian Merino Wool • 240 GSM", "Relaxed straight leg with clean break.", "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85", true, false, null, 168m, 4.8m, 152, "AUR-M26-209", "Relaxed Tropical Wool Drawstring Trousers", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, null, "Machine wash cold. Tumble dry low.", 2, "aur-m-04", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Interlock-knit from extra-long-staple California Supima cotton for an opaque, architectural drape and a high-density ribbed collar that never loses shape.", "100% Supima® Cotton • 310 GSM", "Structured boxy fit.", "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85", true, false, null, 64m, 4.9m, 440, "AUR-M26-214", "Heavyweight 310GSM Supima Cotton Crew Tee", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 5, "Machine wash warm. Tumble dry low.", 1, "aur-c-01", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Engineered for active play with double-layer articulated knee panels, low-profile bellows pockets, and ultra-soft GOTS certified organic cotton fleece.", "95% GOTS Organic Cotton, 5% Elastane • 340 GSM", "True to age with grow-with-me ribbed ankle cuffs.", "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85", true, true, 70m, 58m, 4.9m, 224, "AUR-C26-301", "Organic Cotton Reinforced Cargo Joggers", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, 6, "Machine wash cold gentle cycle.", 3, "aur-c-02", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Onion-quilted water-repellent shell lined in brushed organic cotton jersey, finished with corduroy collar trim, antique snaps, and an interior write-in name label.", "100% Recycled Polyamide Shell, GOTS Organic Cotton Lining", "Regular fit with room for knitwear underneath.", "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85", true, true, null, 86m, 4.9m, 138, "AUR-C26-305", "Quilted Heritage Chore Jacket", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, null, "Machine wash cold inside out.", 1, "aur-c-03", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Peached organic cotton twill trousers featuring an easy pull-on elastic waist with internal button adjusters for a customizable, sibling-ready fit.", "98% Organic Cotton Twill, 2% Elastane • 260 GSM", "Relaxed straight leg with adjustable waist.", "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85", true, false, null, 54m, 4.8m, 112, "AUR-C26-309", "Soft Stretch Organic Twill Chino Pants", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, null, "Machine wash cold. Tumble dry low.", 2, "aur-c-04", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Yarn-dyed maritime stripes knitted on breathable loopback organic French terry. Pre-washed for immediate softness and lasting shape retention.", "100% GOTS Organic Loopback Cotton • 360 GSM", "Relaxed everyday fit.", "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85", "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85", true, false, null, 48m, 4.9m, 165, "AUR-C26-312", "Breton Striped French Terry Pullover", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "ProductColors",
                columns: new[] { "Id", "Hex", "ImageUrl", "Name", "ProductId", "SortOrder" },
                values: new object[,]
                {
                    { 1, "#D6C7B2", "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=85", "Champagne Sand", 1, 0 },
                    { 2, "#141414", "https://images.unsplash.com/photo-1509631179647-0177331693ae?auto=format&fit=crop&w=900&q=85", "Obsidian Ink", 1, 1 },
                    { 3, "#4A3728", "https://images.unsplash.com/photo-1582418702059-97ebafb35d09?auto=format&fit=crop&w=900&q=85", "Espresso Bark", 1, 2 },
                    { 4, "#E5DEC9", "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=900&q=85", "Warm Oatmeal", 2, 0 },
                    { 5, "#141414", "https://images.unsplash.com/photo-1539533018447-63fcce2678e3?auto=format&fit=crop&w=900&q=85", "Obsidian Ink", 2, 1 },
                    { 6, "#F3EFEA", null, "Warm Alabaster", 3, 0 },
                    { 7, "#6B705C", null, "Sage Olive", 3, 1 },
                    { 8, "#B5654D", null, "Terracotta Clay", 3, 2 },
                    { 9, "#FAF9F6", null, "Ivory Chalk", 4, 0 },
                    { 10, "#141414", null, "Obsidian Ink", 4, 1 },
                    { 11, "#C8A97E", null, "Champagne Gold", 4, 2 },
                    { 12, "#C3B091", "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85", "Desert Khaki", 5, 0 },
                    { 13, "#1E293B", "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85", "Midnight Navy", 5, 1 },
                    { 14, "#141414", "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=900&q=85", "Obsidian Ink", 5, 2 },
                    { 15, "#3A4F41", "https://images.unsplash.com/photo-1617137968427-85924c800a22?auto=format&fit=crop&w=900&q=85", "Forest Moss", 6, 0 },
                    { 16, "#27272A", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85", "Charcoal Marl", 6, 1 },
                    { 17, "#374151", null, "Slate Anthracite", 7, 0 },
                    { 18, "#0F172A", null, "Deep Navy", 7, 1 },
                    { 19, "#8B7D6B", null, "Warm Taupe", 7, 2 },
                    { 20, "#FAF9F6", null, "Warm Alabaster", 8, 0 },
                    { 21, "#141414", null, "Obsidian Ink", 8, 1 },
                    { 22, "#C8A97E", null, "Champagne Sand", 8, 2 },
                    { 23, "#B86B4B", "https://images.unsplash.com/photo-1519238263530-99bdd11df2ea?auto=format&fit=crop&w=900&q=85", "Canyon Clay", 9, 0 },
                    { 24, "#556B2F", "https://images.unsplash.com/photo-1622290291468-a28f7a7dc6a8?auto=format&fit=crop&w=900&q=85", "Olive Leaf", 9, 1 },
                    { 25, "#141414", "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85", "Obsidian Ink", 9, 2 },
                    { 26, "#1E293B", "https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=85", "Midnight Navy", 10, 0 },
                    { 27, "#EADBC8", "https://images.unsplash.com/photo-1514090458221-65bb69cf63e6?auto=format&fit=crop&w=900&q=85", "Warm Buttercream", 10, 1 },
                    { 28, "#C8B598", null, "Warm Khaki", 11, 0 },
                    { 29, "#1D3557", null, "Classic Navy", 11, 1 },
                    { 30, "#84A59D", null, "Sage Mist", 11, 2 },
                    { 31, "#2B3A4A", null, "Alabaster / Navy", 12, 0 },
                    { 32, "#C06C54", null, "Alabaster / Clay", 12, 1 }
                });

            migrationBuilder.InsertData(
                table: "ProductSizes",
                columns: new[] { "Id", "Label", "ProductId", "SortOrder" },
                values: new object[,]
                {
                    { 1, "XS", 1, 0 },
                    { 2, "S", 1, 1 },
                    { 3, "M", 1, 2 },
                    { 4, "L", 1, 3 },
                    { 5, "XL", 1, 4 },
                    { 6, "XS", 2, 0 },
                    { 7, "S", 2, 1 },
                    { 8, "M", 2, 2 },
                    { 9, "L", 2, 3 },
                    { 10, "XL", 2, 4 },
                    { 11, "XS", 3, 0 },
                    { 12, "S", 3, 1 },
                    { 13, "M", 3, 2 },
                    { 14, "L", 3, 3 },
                    { 15, "XL", 3, 4 },
                    { 16, "XS", 4, 0 },
                    { 17, "S", 4, 1 },
                    { 18, "M", 4, 2 },
                    { 19, "L", 4, 3 },
                    { 20, "XL", 4, 4 },
                    { 21, "XS", 5, 0 },
                    { 22, "S", 5, 1 },
                    { 23, "M", 5, 2 },
                    { 24, "L", 5, 3 },
                    { 25, "XL", 5, 4 },
                    { 26, "XS", 6, 0 },
                    { 27, "S", 6, 1 },
                    { 28, "M", 6, 2 },
                    { 29, "L", 6, 3 },
                    { 30, "XL", 6, 4 },
                    { 31, "XS", 7, 0 },
                    { 32, "S", 7, 1 },
                    { 33, "M", 7, 2 },
                    { 34, "L", 7, 3 },
                    { 35, "XL", 7, 4 },
                    { 36, "XS", 8, 0 },
                    { 37, "S", 8, 1 },
                    { 38, "M", 8, 2 },
                    { 39, "L", 8, 3 },
                    { 40, "XL", 8, 4 },
                    { 41, "4Y", 9, 0 },
                    { 42, "6Y", 9, 1 },
                    { 43, "8Y", 9, 2 },
                    { 44, "10Y", 9, 3 },
                    { 45, "12Y", 9, 4 },
                    { 46, "4Y", 10, 0 },
                    { 47, "6Y", 10, 1 },
                    { 48, "8Y", 10, 2 },
                    { 49, "10Y", 10, 3 },
                    { 50, "12Y", 10, 4 },
                    { 51, "4Y", 11, 0 },
                    { 52, "6Y", 11, 1 },
                    { 53, "8Y", 11, 2 },
                    { 54, "10Y", 11, 3 },
                    { 55, "12Y", 11, 4 },
                    { 56, "4Y", 12, 0 },
                    { 57, "6Y", 12, 1 },
                    { 58, "8Y", 12, 2 },
                    { 59, "10Y", 12, 3 },
                    { 60, "12Y", 12, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId_ProductId_ProductColorId_ProductSizeId",
                table: "CartItems",
                columns: new[] { "CartId", "ProductId", "ProductColorId", "ProductSizeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductColorId",
                table: "CartItems",
                column: "ProductColorId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductSizeId",
                table: "CartItems",
                column: "ProductSizeId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_CartToken",
                table: "Carts",
                column: "CartToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_PromoCodeId",
                table: "Carts",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Name",
                table: "Departments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductColors_ProductId_Name",
                table: "ProductColors",
                columns: new[] { "ProductId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Code",
                table: "Products",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_DepartmentId",
                table: "Products",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSizes_ProductId_Label",
                table: "ProductSizes",
                columns: new[] { "ProductId", "Label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_Code",
                table: "PromoCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItems_ProductId",
                table: "WishlistItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItems_VisitorToken_ProductId",
                table: "WishlistItems",
                columns: new[] { "VisitorToken", "ProductId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "WishlistItems");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "ProductColors");

            migrationBuilder.DropTable(
                name: "ProductSizes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "PromoCodes");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
