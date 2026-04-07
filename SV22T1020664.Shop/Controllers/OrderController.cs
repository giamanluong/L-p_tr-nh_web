using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Sales;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Order;
using SV22T1020664.Shop.Services;

namespace SV22T1020664.Shop.Controllers
{
    public class OrderController : Controller
    {
        private readonly CustomerAccountService _customerAccountService;

        public OrderController(CustomerAccountService customerAccountService)
        {
            _customerAccountService = customerAccountService;
        }

        private bool EnsureLoggedIn()
        {
            return ShopContext.IsAuthenticated;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
            var cart = ShopContext.GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            ViewBag.Provinces = await SelectListHelper.ProvincesAsync();
            var customer = await _customerAccountService.GetCustomerAsync(ShopContext.CurrentCustomer!.CustomerID);
            var model = new CheckoutViewModel
            {
                DeliveryProvince = customer?.Province ?? "",
                DeliveryAddress = customer?.Address ?? "",
                Items = cart
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
            model.Items = ShopContext.GetCart();
            ViewBag.Provinces = await SelectListHelper.ProvincesAsync();

            if (!model.Items.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng đang trống.");
                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            int orderID = await SalesDataService.AddOrderAsync(ShopContext.CurrentCustomer!.CustomerID, model.DeliveryAddress, model.DeliveryProvince);
            if (orderID <= 0)
            {
                ModelState.AddModelError("", "Không thể tạo đơn hàng.");
                return View(model);
            }

            foreach (var item in model.Items)
            {
                await SalesDataService.AddDetailAsync(new OrderDetail
                {
                    OrderID = orderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });
            }

            ShopContext.ClearCart();
            TempData["Success"] = $"Đặt hàng thành công. Mã đơn hàng: #{orderID}";
            return RedirectToAction("Details", new { id = orderID });
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput
            {
                Page = page <= 0 ? 1 : page,
                PageSize = 20,
                SearchValue = "",
                Status = 0
            };
            var result = await SalesDataService.ListOrdersByCustomerAsync(ShopContext.CurrentCustomer!.CustomerID, input);

            return View(new OrderListViewModel { SearchInput = input, Result = result });
        }

        public async Task<IActionResult> History(int page = 1)
        {
            return await Index(page);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderByCustomerAsync(ShopContext.CurrentCustomer!.CustomerID, id);
            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Index");
            }

            var details = await SalesDataService.ListDetailsAsync(id);
            return View(new OrderDetailsViewModel { Order = order, Details = details });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderByCustomerAsync(ShopContext.CurrentCustomer!.CustomerID, id);
            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Index");
            }

            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
            {
                TempData["Error"] = "Đơn hàng này không thể hủy.";
                return RedirectToAction("Details", new { id });
            }

            bool success = await SalesDataService.CancelOrderAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Đã hủy đơn hàng." : "Hủy đơn hàng thất bại.";
            return RedirectToAction("Details", new { id });
        }
    }
}
