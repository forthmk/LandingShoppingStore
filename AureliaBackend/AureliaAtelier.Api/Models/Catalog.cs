namespace AureliaAtelier.Api.Models
{
    // Women / Men / Children
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    // Pants & Trousers / Tops & Shirts / Outerwear & Knitwear
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    public class Product
    {
        public int Id { get; set; }

        /// <summary>Public product code used by the storefront, e.g. "aur-w-01".</summary>
        public string Code { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public bool IsBestSeller { get; set; }
        public int? BestSellerRank { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }

        public string Description { get; set; } = string.Empty;
        public string Fabric { get; set; } = string.Empty;
        public string Care { get; set; } = string.Empty;
        public string FitNote { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string HoverImageUrl { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductColor> Colors { get; set; } = new List<ProductColor>();
        public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
    }

    public class ProductColor
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Hex { get; set; } = string.Empty;
        /// <summary>Optional colour-specific photo; the storefront falls back to the product image.</summary>
        public string? ImageUrl { get; set; }
        public int SortOrder { get; set; }
    }

    public class ProductSize
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string Label { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }

    /// <summary>Which products a <see cref="Discount"/> covers.</summary>
    public static class DiscountScopes
    {
        public const string All = "All";
        public const string Department = "Department";
        public const string Category = "Category";
        public const string Product = "Product";

        public static readonly string[] Values = { All, Department, Category, Product };
    }

    /// <summary>
    /// A percentage markdown set by an admin, e.g. "Christmas Holiday Sale" 20% off everything,
    /// or 10% off one product. Only the best live discount applies to a product (they do not stack).
    /// </summary>
    public class Discount
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        /// <summary>0.20 = 20% off.</summary>
        public decimal Rate { get; set; }
        public string Scope { get; set; } = DiscountScopes.All;

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        /// <summary>UTC. Null = starts immediately.</summary>
        public DateTime? StartsAt { get; set; }
        /// <summary>UTC. Null = no end date.</summary>
        public DateTime? EndsAt { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
