using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using webBanHang.Models.Entities;

namespace webBanHang.Controllers.Admin
{
	[Authorize(Roles = "Admin")]
	public class AdminUserController : Controller
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;

		public AdminUserController(
			UserManager<ApplicationUser> userManager,
			RoleManager<IdentityRole> roleManager)
		{
			_userManager = userManager;
			_roleManager = roleManager;
		}

		// ================= DANH SÁCH USER =================
		public IActionResult Index()
		{
			ViewBag.Roles = _roleManager.Roles.ToList();

			var users = _userManager.Users.ToList();

			return View(users);
		}

		// ================= ĐỔI ROLE USER =================
		[HttpPost]
		public async Task<IActionResult> ChangeRole(string userId, string roleName)
		{
			var user = await _userManager.FindByIdAsync(userId);

			if (user == null)
				return RedirectToAction("Index");

			var roles = await _userManager.GetRolesAsync(user);

			// XÓA ROLE CŨ
			if (roles.Any())
				await _userManager.RemoveFromRolesAsync(user, roles);

			// THÊM ROLE MỚI
			await _userManager.AddToRoleAsync(user, roleName);

			return RedirectToAction("Index");
		}

		// ================= TẠO ROLE =================
		[HttpPost]
		public async Task<IActionResult> CreateRole(string roleName)
		{
			if (!string.IsNullOrWhiteSpace(roleName))
			{
				var exists = await _roleManager.RoleExistsAsync(roleName);

				if (!exists)
				{
					await _roleManager.CreateAsync(new IdentityRole(roleName));
				}
			}

			return RedirectToAction("Index");
		}

		// ================= XÓA ROLE =================
		public async Task<IActionResult> DeleteRole(string id)
		{
			var role = await _roleManager.FindByIdAsync(id);

			if (role != null)
			{
				await _roleManager.DeleteAsync(role);
			}

			return RedirectToAction("Index");
		}

		// ================= XÓA USER =================
		public async Task<IActionResult> DeleteUser(string id)
		{
			var user = await _userManager.FindByIdAsync(id);

			if (user != null)
			{
				// optional: xóa role trước để tránh lỗi rác dữ liệu
				var roles = await _userManager.GetRolesAsync(user);
				if (roles.Any())
				{
					await _userManager.RemoveFromRolesAsync(user, roles);
				}

				await _userManager.DeleteAsync(user);
			}

			return RedirectToAction("Index");
		}
	}
}