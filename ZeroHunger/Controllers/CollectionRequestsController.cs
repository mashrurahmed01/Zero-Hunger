using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZeroHunger.Helpers;

namespace ZeroHunger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CollectionRequestsController : ControllerBase
    {
        CollectionRequestService collectionRequestService;

        public CollectionRequestsController(CollectionRequestService collectionRequestService)
        {
            this.collectionRequestService = collectionRequestService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var list = collectionRequestService.GetForUser(User.GetRole(), User.GetUserId());
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var request = collectionRequestService.GetById(id);
            if (request == null)
                return NotFound("Collection request not found");

            var role = User.GetRole();
            var userId = User.GetUserId();

            if (role == "Restaurant" && request.RestaurantId != userId)
                return Forbid();
            if (role == "Employee" && request.EmployeeId != userId)
                return Forbid();

            return Ok(request);
        }

        [HttpPost]
        [Authorize(Roles = "Restaurant")]
        public IActionResult Create(CreateCollectionRequestDTO dto)
        {
            try
            {
                if (!collectionRequestService.Create(dto, User.GetUserId()))
                    return BadRequest("Failed to create collect request");
                return Ok(new { message = "Collect request created" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/accept")]
        [Authorize(Roles = "Admin")]
        public IActionResult Accept(int id, AssignEmployeeDTO dto)
        {
            try
            {
                if (!collectionRequestService.Accept(id, dto.EmployeeId))
                    return BadRequest("Failed to accept collect request");
                return Ok(new { message = "Collect request accepted and employee assigned" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/collect")]
        [Authorize(Roles = "Employee")]
        public IActionResult Collect(int id)
        {
            try
            {
                if (!collectionRequestService.Collect(id, User.GetUserId()))
                    return BadRequest("Failed to mark request as collected");
                return Ok(new { message = "Food collected" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/complete")]
        [Authorize(Roles = "Employee")]
        public IActionResult Complete(int id, CompleteRequestDTO dto)
        {
            try
            {
                if (!collectionRequestService.Complete(id, User.GetUserId(), dto))
                    return BadRequest("Failed to complete collect request");
                return Ok(new { message = "Food distributed and request completed" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
