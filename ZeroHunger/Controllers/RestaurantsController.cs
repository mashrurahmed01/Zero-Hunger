using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZeroHunger.Helpers;

namespace ZeroHunger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RestaurantsController : ControllerBase
    {
        RestaurantService restaurantService;

        public RestaurantsController(RestaurantService restaurantService)
        {
            this.restaurantService = restaurantService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAll()
        {
            return Ok(restaurantService.GetAll());
        }

        [HttpGet("me")]
        [Authorize(Roles = "Restaurant")]
        public IActionResult GetMe()
        {
            var restaurant = restaurantService.GetById(User.GetUserId());
            if (restaurant == null)
                return NotFound("Restaurant not found");
            return Ok(restaurant);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetById(int id)
        {
            var restaurant = restaurantService.GetById(id);
            if (restaurant == null)
                return NotFound("Restaurant not found");
            return Ok(restaurant);
        }
    }
}
