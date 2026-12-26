using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    // Bound from the query string: GET api/products?page=1&pageSize=10&description=gold&categoryIds=1&categoryIds=2&minPrice=50&maxPrice=500
    public class ProductSearchQuery
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public string? Description { get; set; }
        public int[] CategoryIds { get; set; } = Array.Empty<int>();
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
