using ASC.Business.Interfaces;
using ASC.Model.Models;
using ASC.Utilities;
using ASC.Web.Areas.ServiceRequests.Models;
using ASC.Web.Controllers;
using ASC.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASC.Web.Areas.ServiceRequests.Controllers
{
    [Area("ServiceRequests")]
    [Authorize]
    public class DashboardController : BaseController
    {
        private readonly IServiceRequestOperations _serviceRequestOperations;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(
            IServiceRequestOperations serviceRequestOperations,
            UserManager<IdentityUser> userManager)
        {
            _serviceRequestOperations = serviceRequestOperations;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(string? status)
        {
            var currentUser = HttpContext.User.GetCurrentUserDetails();
            if (currentUser == null || string.IsNullOrEmpty(currentUser.Email))
            {
                return Unauthorized();
            }

            var role = ResolveRole();
            IEnumerable<ServiceRequest> requests;

            if (role == "Admin")
            {
                requests = await _serviceRequestOperations.GetServiceRequestsByQuery(Queries.AdminQuery(status ?? "All"));
            }
            else if (role == "Engineer")
            {
                requests = await _serviceRequestOperations.GetServiceRequestsByQuery(Queries.EngineerQuery(currentUser.Email, status ?? "All"));
            }
            else
            {
                requests = await _serviceRequestOperations.GetServiceRequestsByQuery(Queries.CustomerQuery(currentUser.Email, status ?? "All"));
            }

            var engineerNames = new List<string>();
            if (role == "Admin")
            {
                var engineers = await _userManager.GetUsersInRoleAsync("Engineer");
                engineerNames = engineers.Select(e => e.Email ?? string.Empty).Where(e => !string.IsNullOrEmpty(e)).ToList();
            }

            return View(new DashboardViewModel
            {
                ServiceRequests = requests.OrderByDescending(r => r.CreatedDate).ToList(),
                StatusFilter = status ?? "All",
                CurrentRole = role,
                AvailableEngineers = engineerNames
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Engineer")]
        public async Task<IActionResult> UpdateStatus(string partitionKey, string rowKey, string status, string? assignedEngineer)
        {
            var existing = await _serviceRequestOperations.GetServiceRequestAsync(partitionKey, rowKey);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Status = status;
            if (!string.IsNullOrEmpty(assignedEngineer))
            {
                existing.ServiceEngineer = assignedEngineer;
            }
            if (status == "Complete")
            {
                existing.CompletedDate = DateTime.UtcNow;
            }
            existing.UpdatedBy = HttpContext.User.GetCurrentUserDetails()?.Name ?? string.Empty;

            await _serviceRequestOperations.UpdateServiceRequestAsync(existing);
            return RedirectToAction("Dashboard");
        }

        private string ResolveRole()
        {
            if (HttpContext.User.IsInRole("Admin")) return "Admin";
            if (HttpContext.User.IsInRole("Engineer")) return "Engineer";
            return "User";
        }
    }
}
