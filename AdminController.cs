using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadraApi.Data;
using NadraApi.Models;

namespace NadraApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1️⃣ View all citizens
        [HttpGet("citizens")]
        public IActionResult GetCitizens()
        {
            return Ok(_context.Citizens.ToList());
        }

        // 2️⃣ View all update requests
        [HttpGet("update-requests")]
        public IActionResult GetUpdateRequests()
        {
            return Ok(_context.CitizenUpdateRequests.ToList());
        }

        // 3️⃣ Approve update request
        [HttpPost("approve/{id}")]
        public IActionResult ApproveRequest(int id)
        {
            var request = _context.CitizenUpdateRequests.Find(id);
            if (request == null) return NotFound();

            request.Status = "Approved";

            var citizen = _context.Citizens.Find(request.CitizenId);
            if (citizen != null)
            {
                // Example: only update Address
                if (request.RequestedField == "Address")
                {
                    citizen.Address = request.NewValue;
                }
            }

            _context.SaveChanges();
            return Ok("Update approved");
        }

        // 4️⃣ Reject update request
        [HttpPost("reject/{id}")]
        public IActionResult RejectRequest(int id)
        {
            var request = _context.CitizenUpdateRequests.Find(id);
            if (request == null) return NotFound();

            request.Status = "Rejected";
            _context.SaveChanges();

            return Ok("Update rejected");
        }
    }
}

