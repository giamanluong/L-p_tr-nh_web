using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020664.Models.Partner;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Account;
using SV22T1020664.Shop.Services;

namespace SV22T1020664.Shop.Controllers
{
    public class AccountController : Controller
    {
        private readonly CustomerAccountService _customerAccountService;

        public AccountController(CustomerAccountService customerAccountService)
        {
            _customerAccountService = customerAccountService;
        }

        private async Task LoadProvincesAsync(string? selected = null)
        {
            var provinces = await SelectListHelper.ProvincesAsync();
            foreach (var item in provinces)
                item.Selected = item.Value == selected;
            ViewBag.Provinces = provinces;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (ShopContext.IsAuthenticated)
                return RedirectToAction("Index", "Product");
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var customer = await _customerAccountService.AuthorizeAsync(model.Email, model.Password);
            if (customer == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            ShopContext.SetCustomer(customer);
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await LoadProvincesAsync();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            await LoadProvincesAsync(model.Province ?? "");
            if (!ModelState.IsValid)
                return View(model);

            var emailRegex = new System.Text.RegularExpressions.Regex(@"^[a-z0-9.]{6,30}@gmail\.com$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!emailRegex.IsMatch(model.Email.Trim()))
            {
                ModelState.AddModelError(nameof(model.Email), "Email phải có dạng tên@gmail.com, phần tên dài 6-30 ký tự và chỉ gồm chữ, số, dấu chấm.");
                return View(model);
            }

            var existed = await _customerAccountService.GetCustomerByEmailAsync(model.Email);
            if (existed != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Tài khoản này đã sử dụng, vui lòng đăng ký lại email.");
                return View(model);
            }

            var customer = new Customer
            {
                CustomerName = model.CustomerName.Trim(),
                ContactName = model.CustomerName.Trim(),
                Province = model.Province.Trim(),
                Address = model.Address.Trim(),
                Phone = model.Phone.Trim(),
                Email = model.Email.Trim(),
                Password = model.Password,
                IsLocked = false
            };

            int newId = await _customerAccountService.RegisterAsync(customer);
            if (newId <= 0)
            {
                ModelState.AddModelError("", "Đăng ký thất bại.");
                return View(model);
            }

            TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!ShopContext.IsAuthenticated)
                return RedirectToAction("Login");

            var customer = await _customerAccountService.GetCustomerAsync(ShopContext.CurrentCustomer!.CustomerID);
            if (customer == null)
                return RedirectToAction("Login");

            await LoadProvincesAsync(customer.Province);
            var model = new ProfileViewModel
            {
                CustomerID = customer.CustomerID,
                CustomerName = customer.CustomerName,
                ContactName = customer.ContactName,
                Province = customer.Province,
                Address = customer.Address,
                Phone = customer.Phone,
                Email = customer.Email
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ShopContext.IsAuthenticated)
                return RedirectToAction("Login");

            await LoadProvincesAsync(model.Province);
            if (!ModelState.IsValid)
                return View(model);

            var other = await _customerAccountService.GetCustomerByEmailAsync(model.Email);
            if (other != null && other.CustomerID != model.CustomerID)
            {
                ModelState.AddModelError(nameof(model.Email), "Email này đã được sử dụng.");
                return View(model);
            }

            var current = await _customerAccountService.GetCustomerAsync(model.CustomerID);
            if (current == null)
                return RedirectToAction("Login");

            current.CustomerName = model.CustomerName.Trim();
            current.ContactName = model.CustomerName.Trim();
            current.Province = model.Province.Trim();
            current.Address = model.Address.Trim();
            current.Phone = model.Phone.Trim();
            current.Email = model.Email.Trim();

            bool success = await _customerAccountService.UpdateProfileAsync(current);
            if (!success)
            {
                ModelState.AddModelError("", "Cập nhật thông tin không thành công.");
                return View(model);
            }

            var refreshed = await _customerAccountService.GetCustomerAsync(model.CustomerID);
            if (refreshed != null)
                ShopContext.SetCustomer(refreshed);

            ViewBag.Success = "Đã cập nhật thông tin cá nhân.";
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (!ShopContext.IsAuthenticated)
                return RedirectToAction("Login");
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ShopContext.IsAuthenticated)
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
                return View(model);

            bool success = await _customerAccountService.ChangePasswordAsync(ShopContext.CurrentCustomer!.CustomerID, model.CurrentPassword, model.NewPassword);
            if (!success)
            {
                ModelState.AddModelError("", "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            var customer = await _customerAccountService.GetCustomerAsync(ShopContext.CurrentCustomer!.CustomerID);
            if (customer != null)
                ShopContext.SetCustomer(customer);

            ViewBag.Success = "Đổi mật khẩu thành công.";
            ModelState.Clear();
            return View(new ChangePasswordViewModel());
        }

        public IActionResult Logout()
        {
            ShopContext.Logout();
            return RedirectToAction("Login");
        }
    }
}