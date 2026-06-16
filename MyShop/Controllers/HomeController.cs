using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyShop.Data;
using MyShop.Dto;

namespace MyShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        public readonly AppDbContext dbContext;
        public readonly IMapper mapper;
        public HomeController(AppDbContext _dbContext, IMapper _mapper)
        {
            dbContext = _dbContext;
            mapper = _mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetProducts()
        {
            var products = await dbContext.Product.Include(p => p.Category).ToListAsync();
            if (products == null)
            {
                return NotFound();
            }

            var ProductDto = mapper.Map<List<ProductDto>>(products);
            return Ok(ProductDto);


        }
        [HttpGet("g")]
        public  ActionResult Get()
        {
            return Ok("helouidin lkjsocn");

        }
    }
}
