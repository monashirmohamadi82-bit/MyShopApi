using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyShop.Data;
using MyShop.Dto;
using MyShop.Models;

namespace MyShop.Controllers
{
    [Authorize]
    [Route("api/[Controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        public CategoryController(AppDbContext _dbContext, IMapper _mapper)
        {
            dbContext= _dbContext;
            mapper= _mapper;
        }

        ///select all category
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        {
            var categories = await dbContext.Category.ToListAsync();
            if (categories == null)
            {
                return NotFound();
            }

            var categoriesDto=mapper.Map<List<CategoryDto>>(categories);
            return Ok(categoriesDto);

        }


        //select by id category
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var category = await dbContext.Category.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var categoryDto = mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);

        }

        ///add category
        [Authorize(Roles ="Admin")]
        [HttpPost]

        public async Task<ActionResult> CraeteCategory(CategoryDto _categoryDto)
        {
           
            var category = mapper.Map<Category>(_categoryDto);
            dbContext.Add(category);
            await dbContext.SaveChangesAsync();
            return Ok(category);

        }


        //delete category
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {

            var category = await dbContext.Category.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            dbContext.Remove(category);
            dbContext.SaveChanges();
            return Ok("Deleted");


        }
    }
}
