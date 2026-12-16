namespace AureliaAtelier.Api.Models.Dtos
{
    // Shapes match what the React storefront already uses, so the UI needs no remapping.
    public class ColorDto
    {
        public string Name { get; set; } = string.Empty;
        public string Hex { get; set; } = string.Empty;
        public string? Image { get; set; }
    }

    public class ProductDto
    {
        public string Id { get; set; } = string.Empty;          // product code, e.g. "aur-w-01"
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        /// <summary>Name of the live sale lowering <see cref="Price"/>, e.g. "Christmas Holiday Sale".</summary>
        public string? SaleName { get; set; }
        /// <summary>0.20 = 20% off; null when no sale applies.</summary>
        public decimal? SaleRate { get; set; }
        public bool IsBestSeller { get; set; }
        public int? BestSellerRank { get; set; }
        public decimal Rating { get; set; }
        public int Reviews { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Fabric { get; set; } = string.Empty;
        public string Care { get; set; } = string.Empty;
        public string FitNote { get; set; } = string.Empty;
        public List<string> Sizes { get; set; } = new();
        public List<ColorDto> Colors { get; set; } = new();
        public string Image { get; set; } = string.Empty;
        public string HoverImage { get; set; } = string.Empty;
    }

    public class ProductQuery
    {
        public string? Department { get; set; }   // Women | Men | Children (omit or "All" for everything)
        public string? Category { get; set; }     // e.g. "Pants & Trousers" (omit or "All Items")
        public string? Search { get; set; }
        public string? Sort { get; set; }         // featured | price-asc | price-desc | rating
    }
}
