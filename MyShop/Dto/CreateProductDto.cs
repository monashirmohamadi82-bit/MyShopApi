using System.ComponentModel.DataAnnotations;

namespace MyShop.Dto
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }

        [Range(1,100000)]
        public float Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
        
    }
}
