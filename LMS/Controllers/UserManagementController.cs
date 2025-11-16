using LMS.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : Controller
    {
        string GenerateJwtToken(string username)
        {
            var key = "26456dkj[i753(947kdl90rioe]utu9405u9]fg";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            };

            var token = new JwtSecurityToken(
                issuer: "LMS",
                audience: "LMS",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(Login user)
        {
            bool isSuccess = false;
            if (user.Username == "admin" && user.Password == "123456")
            {
                isSuccess = true;

                var token = GenerateJwtToken(user.Username);

                return Ok(new
                {
                    isSuccess,
                    userName = user.Username,
                    token
                });
            }
            else
            {
                return Ok(new
                {
                    isSuccess,
                    message = "Please Enter Valid User Info!"
                });
            }
        }
    }
}
