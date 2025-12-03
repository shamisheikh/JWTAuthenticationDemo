using JWTAuthenticationWebAPI.DBContext;
using JWTAuthenticationWebAPI.DBModel;
using JWTAuthenticationWebAPI.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTAuthenticationWebAPI.Controllers
{
    [Route("api/[controller]")] //https://localhost:7004/api/Auth/login
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MyDBContext _context;
        public AuthController(IConfiguration configuration, MyDBContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            var user = _context.Users.Where(user => user.Email == login.Email && user.Password == login.Password).FirstOrDefault();
            if (user == null)
            {
                return Unauthorized(new { Message = "Invalid username or password" });
            }

            string token = GenerateJWTToken(user);

            // 3. Set HttpOnly Cookie
            //var cookieOptions = new CookieOptions
            //{
            //    HttpOnly = true,
            //    Secure = false,             // only over HTTPS
            //    SameSite = SameSiteMode.Lax,
            //    Expires = DateTime.UtcNow.AddHours(1)
            //};

            //Response.Cookies.Append("jwt_token", token, cookieOptions);

            return Ok(new { token});
        }
        [Authorize]
        [HttpGet("products")]
        public IActionResult GetProducts()
        {
            var data = new List<string> { "Laptop", "Mobile", "Keyboard" };
            return Ok(data);
        }

        private string GenerateJWTToken(User login)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]?? ""));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, login.UserID.ToString()),
                new Claim("PersonName", login.PersonName?? ""),
                new Claim(ClaimTypes.Name, login.Email?? ""),
                new Claim("Gender", login.Gender ?? "")
            };
            double duration = double.TryParse(_configuration["Jwt:DurationInMinutes"], out var d) ? d : 60;

            var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(duration),
            signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
