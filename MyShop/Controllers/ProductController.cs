using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyShop.Data;
using MyShop.Dto;
using MyShop.Models;
using MyShop.Profiles;

namespace MyShop.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    
    public class ProductController : ControllerBase
    {
        
        public readonly AppDbContext dbContext;
        public readonly IMapper mapper;
        public ProductController(AppDbContext _dbContext, IMapper _mapper)
        {
            dbContext=_dbContext;
            mapper=_mapper;
        }


        [Authorize]
        [HttpGet("testException")]
        public IActionResult Test()
        {
            throw new Exception("This is a test error!");
        }


        ///select all product
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetProducts()
        {
            var products= await dbContext.Product.Include(p=> p.Category).ToListAsync();
            if(products== null) {
                return NotFound();
            }

            var ProductDto=mapper.Map<List<ProductDto>>(products);
            return Ok(ProductDto);


        }
        //select search and filter product
        [HttpGet("SearchAndFilter")]
        public async Task<ActionResult<List<ProductDto>>> GetProductsSearchAndFilter(
            [FromQuery] ProductQueryDto productQuery
            )
        {
            var query=dbContext.Product.AsQueryable();
            if (!string.IsNullOrWhiteSpace(productQuery.Search))
            {
                {
                    query = query.Where(p =>
                    p.Name.Contains(productQuery.Search)

                    );

                }
            }

            if (productQuery.MinPrice.HasValue) {
                {
                    query = query.Where(p =>
                    p.Price >= productQuery.MinPrice.Value

                    );

                }
            }

            if (productQuery.MaxPrice.HasValue)
            {
                {
                    query = query.Where(p =>
                    p.Price <= productQuery.MinPrice.Value

                    );

                }
            }


            var products=await query.ToListAsync();
            var result = mapper.Map<List<ProductDto>>(products);

            return Ok(products);

        }



        //select by id product
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await dbContext.Product
         .Include(p => p.Category)   
         .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) {
                return NotFound();
            }
            var productDto = mapper.Map<ProductDto>(product);

            return Ok(productDto);
        
        }


        ///add product
        //[Authorize]
        //    [HttpPost]
        //public async Task<ActionResult> CreatProduct(CreateProductDto _product) {

        //    var product = mapper.Map<Product>(_product);
        //    dbContext.Product.Add(product);
        //    await dbContext.SaveChangesAsync();
        //    return Ok(product);

        //}

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreatProduct(CreateProductDto _product)
        {
            
                var product = mapper.Map<Product>(_product);

                dbContext.Product.Add(product);

                await dbContext.SaveChangesAsync();

                return Ok(product);
            
          
            
            
        }

        //delete Product
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id) {
            var product = await dbContext.Product.FindAsync(id);
            if(product == null)
            {
        return NotFound();
        }
            dbContext.Product.Remove(product);
            dbContext.SaveChanges();
            return Ok("Deleted");

    
}

        //update product
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id,UpdateProductDto updateProductDto)
        {
            var product = await dbContext.Product.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }


           mapper.Map(updateProductDto, product);
            await dbContext.SaveChangesAsync();

            return Ok("Updated");

        }

    }
}


