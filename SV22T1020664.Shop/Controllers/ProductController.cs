using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Catalog;
using SV22T1020664.Shop.AppCodes;
using SV22T1020664.Shop.Models.Product;

namespace SV22T1020664.Shop.Controllers
{
    public class ProductController : Controller
    {
        private async Task LoadFiltersAsync(int categoryID = 0, int supplierID = 0)
        {
            var categories = await SelectListHelper.CategoriesAsync();
            var suppliers = await SelectListHelper.SuppliersAsync();

            ViewBag.Categories = new List<SelectListItem> { new SelectListItem { Value = "0", Text = "Tất cả loại hàng" } };
            ViewBag.Suppliers = new List<SelectListItem> { new SelectListItem { Value = "0", Text = "Tất cả nhà cung cấp" } };
            ((List<SelectListItem>)ViewBag.Categories).AddRange(categories);
            ((List<SelectListItem>)ViewBag.Suppliers).AddRange(suppliers);

            foreach (var item in (List<SelectListItem>)ViewBag.Categories)
                item.Selected = item.Value == categoryID.ToString();
            foreach (var item in (List<SelectListItem>)ViewBag.Suppliers)
                item.Selected = item.Value == supplierID.ToString();
        }

        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            input.Page = input.Page <= 0 ? 1 : input.Page;
            input.PageSize = input.PageSize <= 0 ? ApplicationContext.PageSize : input.PageSize;
            await LoadFiltersAsync(input.CategoryID, input.SupplierID);
            var result = await CatalogDataService.ListProductsAsync(input);
            ViewBag.SearchInput = input;
            return View(result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction("Index");

            var model = new ProductDetailsViewModel
            {
                Item = product,
                Attributes = await CatalogDataService.ListAttributesAsync(id),
                Photos = await CatalogDataService.ListPhotosAsync(id)
            };
            return View(model);
        }
    }
}
