using ASC.Business.Interfaces;
using ASC.Model.Models;
using ASC.Utilities;
using ASC.Web.Areas.Configuration.Models;
using ASC.Web.Controllers;
using ASC.Web.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace ASC.Web.Areas.Configuration.Controllers
{
    [Area("Configuration")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class MasterDataController : BaseController
    {
        private readonly IMasterDataOperations _masterDataOperations;
        private readonly IMapper _mapper;

        public MasterDataController(IMasterDataOperations masterDataOperations, IMapper mapper)
        {
            _masterDataOperations = masterDataOperations;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> MasterKeys()
        {
            var masterKeys = await _masterDataOperations.GetMasterDataKeysAsync();
            var masterKeysViewModel = _mapper.Map<List<MasterDataKey>, List<MasterDataKeyViewModel>>(masterKeys);
            // Hold all Master Keys in session
            HttpContext.Session.SetObjectAsJson("MasterKeys", masterKeysViewModel);
            return View(new MasterKeysViewModel
            {
                MasterKeys = masterKeysViewModel == null ? null : masterKeysViewModel.ToList(),
                MasterKeyInContext = new MasterDataKeyViewModel { IsActive = true },
                IsEdit = false
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MasterKeys(MasterKeysViewModel masterKeysViewModel)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("MasterKeys");
            }

            var masterDataKey = _mapper.Map<MasterDataKey>(masterKeysViewModel.MasterKeyInContext);

            masterDataKey.UpdatedBy = HttpContext.User.GetCurrentUserDetails().Name;
            if (masterKeysViewModel.IsEdit)
            {
                // Update Master Key
                await _masterDataOperations.UpdateMasterDataKeyAsync(masterDataKey);
            }
            else
            {
                // Insert Master Key — PartitionKey dùng làm nhóm (= Name không có space)
                masterDataKey.RowKey = Guid.NewGuid().ToString();
                masterDataKey.PartitionKey = masterDataKey.Name?.Replace(" ", "") ?? masterDataKey.RowKey;
                masterDataKey.CreatedDate = DateTime.UtcNow;
                masterDataKey.UpdatedDate = DateTime.UtcNow;
                var currentUser = HttpContext.User.GetCurrentUserDetails().Name;
                masterDataKey.CreatedBy = currentUser;
                masterDataKey.UpdatedBy = currentUser;
                await _masterDataOperations.InsertMasterDataKeyAsync(masterDataKey);
            }

            return RedirectToAction("MasterKeys");
        }

        [HttpGet]
        public async Task<IActionResult> MasterValues(string partitionKey)
        {
            var masterKeys = await _masterDataOperations.GetMasterDataKeysAsync();

            // Build SelectList trong controller để tránh EF proxy reflection issues
            var selectItems = masterKeys
                .Where(k => k.IsActive)
                .Select(k => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = k.Name,
                    Text = k.Name,
                    Selected = k.Name == partitionKey
                })
                .ToList();
            selectItems.Insert(0, new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "", Text = "---Select---" });

            ViewBag.MasterKeysList = selectItems;

            var masterValues = new List<MasterDataValue>();
            if (!string.IsNullOrEmpty(partitionKey))
            {
                masterValues = await _masterDataOperations.GetMasterDataValuesAsync(partitionKey);
            }

            var masterValuesViewModel = new MasterValuesViewModel
            {
                MasterValues = _mapper.Map<List<MasterDataValueViewModel>>(masterValues),
                MasterValueInContext = new MasterDataValueViewModel
                {
                    PartitionKey = partitionKey ?? "",
                    IsActive = true
                },
                IsEdit = false
            };

            ViewBag.PartitionKey = partitionKey ?? "";

            return View(masterValuesViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> MasterValues(MasterValuesViewModel masterValuesViewModel)
        {
            if (ModelState.IsValid)
            {
                var masterDataValue = _mapper.Map<MasterDataValue>(masterValuesViewModel.MasterValueInContext);

                masterDataValue.UpdatedBy = HttpContext.User.GetCurrentUserDetails().Name;
                if (masterValuesViewModel.IsEdit)
                {
                    await _masterDataOperations.UpdateMasterDataValueAsync(masterDataValue);
                }
                else
                {
                    // Gán RowKey và CreatedDate khi tạo mới
                    masterDataValue.RowKey = Guid.NewGuid().ToString();
                    masterDataValue.CreatedDate = DateTime.UtcNow;
                    masterDataValue.UpdatedDate = DateTime.UtcNow;
                    var currentUser = HttpContext.User.GetCurrentUserDetails().Name;
                    masterDataValue.CreatedBy = currentUser;
                    masterDataValue.UpdatedBy = currentUser;
                    await _masterDataOperations.InsertMasterDataValueAsync(masterDataValue);
                }
            }

            return RedirectToAction("MasterValues", new { partitionKey = masterValuesViewModel.MasterValueInContext.PartitionKey });
        }

        [HttpPost]
        public async Task<IActionResult> UploadExcel(string? partitionKey)
        {
            var files = Request.Form.Files;
            if (files.Count > 0 && !string.IsNullOrEmpty(partitionKey))
            {
                var file = files[0];
                ExcelPackage.License.SetNonCommercialPersonal("ASC Project");
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++) // Assuming row 1 is header
                        {
                            var name = worksheet.Cells[row, 1].Value?.ToString();
                            var isActiveStr = worksheet.Cells[row, 2].Value?.ToString();
                            bool isActive = false;
                            if (bool.TryParse(isActiveStr, out bool parsedActive))
                            {
                                isActive = parsedActive;
                            }
                            else if (isActiveStr == "1" || isActiveStr?.ToLower() == "true")
                            {
                                isActive = true;
                            }

                            if (!string.IsNullOrEmpty(name))
                            {
                                var masterDataValue = new MasterDataValue(partitionKey, name)
                                {
                                    Name = name,
                                    IsActive = isActive,
                                    CreatedDate = DateTime.UtcNow,
                                    UpdatedDate = DateTime.UtcNow,
                                    CreatedBy = HttpContext.User.GetCurrentUserDetails().Name,
                                    UpdatedBy = HttpContext.User.GetCurrentUserDetails().Name
                                };
                                await _masterDataOperations.InsertMasterDataValueAsync(masterDataValue);
                            }
                        }
                    }
                }
                TempData["Success"] = "Excel uploaded successfully!";
            }
            else
            {
                TempData["Error"] = "Please select a Partition Key and a file to upload.";
            }

            return RedirectToAction("MasterValues", new { partitionKey = partitionKey });
        }
    }
}
