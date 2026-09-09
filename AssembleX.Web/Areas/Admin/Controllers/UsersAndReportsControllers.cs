using AssembleX.Services.Interfaces;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssembleX.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "RequireAdminRole")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserItemViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                var isBlocked = await _userManager.IsLockedOutAsync(u);
                userList.Add(new UserItemViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? u.UserName ?? "User",
                    Role = roles.FirstOrDefault() ?? "Customer",
                    IsBlocked = isBlocked,
                    LockoutEnd = u.LockoutEnd
                });
            }

            // Exclude "Guest" from assignable system roles
            ViewBag.AllRoles = await _roleManager.Roles
                .Where(r => r.Name != null && r.Name.ToLower() != "guest")
                .Select(r => r.Name!)
                .ToListAsync();

            ViewBag.CurrentUserId = _userManager.GetUserId(User);

            return View(userList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string newRole)
        {
            if (string.Equals(newRole, "Guest", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Cannot assign or demote an account to Guest. To restrict access, block the user instead.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (user.Id == currentUserId && !string.Equals(newRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "You cannot remove your own Admin privileges.";
                return RedirectToAction(nameof(Index));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);

            TempData["SuccessMessage"] = $"Role for {user.Email} updated to {newRole}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleBlock(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "You cannot block your own admin account.";
                return RedirectToAction(nameof(Index));
            }

            var isCurrentlyBlocked = await _userManager.IsLockedOutAsync(user);
            if (isCurrentlyBlocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                TempData["SuccessMessage"] = $"User {user.Email} has been unblocked.";
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
                await _userManager.UpdateSecurityStampAsync(user);
                TempData["SuccessMessage"] = $"User {user.Email} has been blocked.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    [Area("Admin")]
    [Authorize(Policy = "RequireStaffRole")]
    public class ReportsController : Controller
    {
        private readonly IReportManager _reportManager;

        public ReportsController(IReportManager reportManager)
        {
            _reportManager = reportManager;
        }

        public async Task<IActionResult> Index()
        {
            var metrics = await _reportManager.GetDashboardMetricsAsync();
            return View(metrics);
        }

        public async Task<IActionResult> DownloadComponentsCsv()
        {
            var bytes = await _reportManager.ExportComponentsCsvAsync();
            return File(bytes, "text/csv", $"AssembleX_Components_{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        public async Task<IActionResult> DownloadBuildsCsv()
        {
            var bytes = await _reportManager.ExportBuildsCsvAsync();
            return File(bytes, "text/csv", $"AssembleX_Builds_{DateTime.UtcNow:yyyyMMdd}.csv");
        }
    }
}
