using ASC.Business.Interfaces;
using ASC.Model.Models;
using ASC.Utilities;
using ASC.Web.Areas.ServiceRequests.Models;
using ASC.Web.Controllers;
using ASC.Web.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASC.Web.Areas.ServiceRequests.Controllers
{
    [Area("ServiceRequests")]
    [Authorize(Roles = "User")]
    public class ServiceRequestController : BaseController
    {
        private readonly IServiceRequestOperations _serviceRequestOperations;
        private readonly IMasterDataCacheOperations _masterDataCacheOperations;
        private readonly IMapper _mapper;

        public ServiceRequestController(
            IServiceRequestOperations serviceRequestOperations,
            IMasterDataCacheOperations masterDataCacheOperations,
            IMapper mapper)
        {
            _serviceRequestOperations = serviceRequestOperations;
            _masterDataCacheOperations = masterDataCacheOperations;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> ServiceRequest()
        {
            await PopulateMasterDataAsync();
            return View(new NewServiceRequestViewModel
            {
                Status = "New",
                RequestedDate = DateTime.UtcNow.Date
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ServiceRequest(NewServiceRequestViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateMasterDataAsync();
                return View(viewModel);
            }

            var currentUser = HttpContext.User.GetCurrentUserDetails();
            if (currentUser == null || string.IsNullOrEmpty(currentUser.Email))
            {
                return Unauthorized();
            }

            var serviceRequest = new ServiceRequest(currentUser.Email)
            {
                VehicleName = viewModel.VehicleName,
                VehicleType = viewModel.VehicleType,
                RequestedServices = viewModel.RequestedServices,
                RequestedDate = viewModel.RequestedDate,
                Status = "New",
                ServiceEngineer = string.Empty,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = currentUser.Name,
                UpdatedBy = currentUser.Name
            };

            await _serviceRequestOperations.CreateServiceRequestAsync(serviceRequest);
            TempData["Success"] = "Service Request created successfully.";
            return RedirectToAction("Dashboard", "Dashboard", new { area = "ServiceRequests" });
        }

        private async Task PopulateMasterDataAsync()
        {
            try
            {
                var vehicleTypes = await _masterDataCacheOperations.GetMasterDataValuesAsync("VehicleType");
                var services = await _masterDataCacheOperations.GetMasterDataValuesAsync("Service");

                ViewBag.VehicleTypes = vehicleTypes
                    .Select(v => new SelectListItem { Value = v.Name, Text = v.Name })
                    .ToList();
                ViewBag.Services = services
                    .Select(s => new SelectListItem { Value = s.Name, Text = s.Name })
                    .ToList();
            }
            catch
            {
                ViewBag.VehicleTypes = new List<SelectListItem>();
                ViewBag.Services = new List<SelectListItem>();
            }
        }
    }
}
