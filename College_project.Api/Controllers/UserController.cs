using College_project.Application.Dtos;
using College_project.Application.Interfacies.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace College_project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
      
        private readonly IConfiguration configuration;

        public UserController(IUserService userService,IConfiguration configuration )
        {
            this.userService = userService;
          
            this.configuration = configuration;
        }
        [HttpGet]
        public IActionResult Getuser()
        {
            var data = userService.Getuser();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Getuserbyid(int id)
        {
            var data = userService.Getuserbyid(id);

            if (data == null)
            {
                return NotFound("User not found");
            }

            return Ok(data);
        }
        [HttpPost]
        public IActionResult Insertuser(UserCreateDto dto)
        {
            try
            {
                var data = userService.Insertuser(dto);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Updateuser(int id, UserCreateDto dto)
        {
            try
            {
                var data = userService.Updateuser(id, dto);

                if (data == null)
                {
                    return NotFound("User not found");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Deleteuser(int id)
        {
            try
            {
                var data = userService.Deleteuser(id);

                if (data == false)
                {
                    return NotFound("User not found");
                }

                return Ok("User deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public IActionResult Login(UserLoginDto dto)
        {
            try
            {
                var data = userService.Login(dto);

                if (data == null)
                {
                    return Unauthorized("Invalid username or password");
                }
              

                var claims = new List<Claim>
               
                {

            new Claim(ClaimTypes.NameIdentifier, data.Id.ToString()),
            new Claim(ClaimTypes.Name, data.UserName),
            new Claim(ClaimTypes.Role, data.RoleName)
        };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:Key"])
                );

                var credentials = new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256
                );

                var token = new JwtSecurityToken(
                    issuer: configuration["Jwt:Issuer"],
                    audience: configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: credentials
                );

                data.Token = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //UserDetails//


        [HttpGet("userdetails")]
        public IActionResult GetUserDetails()
        {
            var data = userService.GetAll();
            return Ok(data);
        }

        [HttpGet("userdetails/{id}")]
        public IActionResult GetUserDetailsById(int id)
        {
            var data = userService.GetUserDetailsbyid(id);

            if (data == null)
            {
                return NotFound("UserDetails not found");
            }

            return Ok(data);
        }
        [HttpPost("userdetails")]
        public IActionResult Insertuserdetails(UserDetailsDto dto)
        {
            try
            {
                var data = userService.Insertuserdetails(dto);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("userdetails/{id}")]
        public IActionResult Updateuserdetails(int id, UserDetailsDto dto)
        {
            try
            {
                var data = userService.Updateuserdetails(id, dto);

                if (data == null)
                {
                    return NotFound("UserDetails not found");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("userdetails/{id}")]
        public IActionResult Deleteuserdetails(int id)
        {
            try
            {
                var data = userService.Deleteuserdetails(id);

                if (data == false)
                {
                    return NotFound("UserDetails not found");
                }

                return Ok("UserDetails deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
 