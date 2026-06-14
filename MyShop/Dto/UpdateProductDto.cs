using System.ComponentModel.DataAnnotations;

namespace MyShop.Dto
{
    public class UpdateProductDto
    {
        public string Name  { get; set; }
        [Range(1, 100000)]
        public float Price { get; set; }
    }
}
