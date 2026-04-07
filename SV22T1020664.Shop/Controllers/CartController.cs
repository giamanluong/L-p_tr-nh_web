using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Sales;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Cart;

namespace SV22T1020664.Shop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View(new CartViewModel { Items = ShopContext.GetCart() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productID, int quantity = 1, string returnUrl = "")
        {
            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null || !product.IsSelling)
            {
                TempData["Error"] = "Mặt hàng không tồn tại hoặc ngừng bán.";
                return Redirect(string.IsNullOrWhiteSpace(returnUrl) ? Url.Action("Index", "Product")! : returnUrl);
            }

            ShopContext.AddToCart(new OrderDetailViewInfo
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "",
                Quantity = quantity <= 0 ? 1 : quantity,
                SalePrice = product.Price
            });

            TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";
            return Redirect(string.IsNullOrWhiteSpace(returnUrl) ? Url.Action("Index", "Cart")! : returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productID, int quantity)
        {
            ShopContext.UpdateCart(productID, quantity);
            TempData["Success"] = "Đã cập nhật giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productID)
        {
            ShopContext.RemoveFromCart(productID);
            TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            ShopContext.ClearCart();
            TempData["Success"] = "Đã xóa toàn bộ giỏ hàng.";
            return RedirectToAction("Index");
        }
    }
}
