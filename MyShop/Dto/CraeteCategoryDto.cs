using System.ComponentModel.DataAnnotations;

namespace MyShop.Dto
{
    public class CraeteCategoryDto
    {
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
