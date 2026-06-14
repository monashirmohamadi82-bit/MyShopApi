using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyShop.Data;
using MyShop.Dto;
using MyShop.Models;
using MyShop.Services;

namespace MyShop.Controllers
{
    [Route("api/autthentication")]
    [ApiController]
    public class AutthenticationController:ControllerBase
    {
        
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly TokenServiec tokenServiec;
        public AutthenticationController(AppDbContext _dbContext,
            IMapper _mapper, TokenServiec _tokenServiec)
        {
         dbContext= _dbContext;
            mapper= _mapper;    
            tokenServiec= _tokenServiec;
        }

        ///register user

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterUserDto RegisterUser)
        {
            if(await dbContext.Users.AnyAsync(u=> u.UserName==RegisterUser.Name)) {

                return BadRequest("UserName already exisits.");
            }

            var user=mapper.Map<User>(RegisterUser);
            user.Password = BCrypt.Net.BCrypt.HashPassword(RegisterUser.Password);
            user.Role = "User";
             dbContext.Add(user);
            dbContext.SaveChanges();
            return Ok("Uaer registered successfully.");
        }

        //loggin user
        [HttpPost("login")]
        public async Task<ActionResult> Loging(LoginUserDto loginUserDto)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u =>
            u.UserName == loginUserDto.UserName);
             if (user == null)
            {
                return Unauthorized("Invalid credentials");
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(loginUserDto.Password, user.Password);

            if (!isValid)
            {
                return Unauthorized("Invalid credentials");
            }
            var token = tokenServiec.CreateToken(user);
            return Ok(new {token});
        }

    }
}
