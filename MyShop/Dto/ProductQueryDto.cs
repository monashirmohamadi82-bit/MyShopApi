namespace MyShop.Dto
{
    public class ProductQueryDto
    {
        public string? Search { get; set; }
        public float? MinPrice { get; set; }
        public float?  MaxPrice { get; set; }

    }
}
