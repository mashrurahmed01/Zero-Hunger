using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ZeroHunger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        AuthService authService;

        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login(LoginDTO dto)
        {
            var result = authService.Login(dto);
            if (result == null)
                return Unauthorized("Invalid email or password");
            return Ok(result);
        }

        [HttpPost("register/restaurant")]
        [AllowAnonymous]
        public IActionResult RegisterRestaurant(RegisterRestaurantDTO dto)
        {
            try
            {
                if (!authService.RegisterRestaurant(dto))
                    return BadRequest("Restaurant registration failed");
                return Ok(new { message = "Restaurant registered" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("register/employee")]
        [Authorize(Roles = "Admin")]
        public IActionResult RegisterEmployee(RegisterEmployeeDTO dto)
        {
            try
            {
                if (!authService.RegisterEmployee(dto))
                    return BadRequest("Employee registration failed");
                return Ok(new { message = "Employee enrolled" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
