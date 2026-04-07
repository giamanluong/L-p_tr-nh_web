using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Common;

namespace SV22T1020664.Shop.AppCodes
{
    public static class SelectListHelper
    {
        public static async Task<List<SelectListItem>> ProvincesAsync()
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "-- Chọn tỉnh/thành --" }
            };
            var provinces = await DictionaryDataService.ListProvincesAsync();
            list.AddRange(provinces.Select(p => new SelectListItem
            {
                Value = p.ProvinceName,
                Text = p.ProvinceName
            }));
            return list;
        }

        public static async Task<List<SelectListItem>> CategoriesAsync()
        {
            var input = new PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = "" };
            var result = await CatalogDataService.ListCategoriesAsync(input);
            return result.DataItems.Select(x => new SelectListItem
            {
                Value = x.CategoryID.ToString(),
                Text = x.CategoryName
            }).ToList();
        }

        public static async Task<List<SelectListItem>> SuppliersAsync()
        {
            var input = new PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = "" };
            var result = await PartnerDataService.ListSuppliersAsync(input);
            return result.DataItems.Select(x => new SelectListItem
            {
                Value = x.SupplierID.ToString(),
                Text = x.SupplierName
            }).ToList();
        }
    }
}
