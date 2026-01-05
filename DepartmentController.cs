using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NadraApi.Data;
using NadraApi.Models;

namespace NadraApi.Controllers
{
    [Authorize(Roles = "DepartmentOfficer")]
    [ApiController]
    [Route("api/department")]
    public class DepartmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1️⃣ Verify citizen by CNIC
        [HttpGet("verify/{cnic}")]
        public IActionResult VerifyCitizen(string cnic)
        {
            var citizen = _context.Citizens
                .FirstOrDefault(c => c.CNIC == cnic);

            if (citizen == null)
                return NotFound("Citizen not found");

            return Ok(citizen);
        }

        // 2️⃣ Submit update request
        [HttpPost("update-request")]
        public IActionResult SubmitUpdateRequest(CitizenUpdateRequest request)
        {
            request.Status = "Pending";
            request.RequestedDate = DateTime.Now;

            _context.CitizenUpdateRequests.Add(request);
            _context.SaveChanges();

            return Ok("Update request submitted");
        }
    }
}

