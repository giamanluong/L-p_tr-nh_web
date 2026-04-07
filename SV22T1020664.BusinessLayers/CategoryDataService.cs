using SV22T1020664.DataLayers.Interfaces;
using SV22T1020664.DataLayers.SQLServer;
using SV22T1020664.Models.Catalog;
using SV22T1020664.Models.Common;

namespace SV22T1020664.BusinessLayers
{
    public static class CategoryDataService
    {
        private static readonly IGenericRepository<Category> categoryDB;

        static CategoryDataService()
        {
            categoryDB = new CategoryRepository(Configuration.ConnectionString);
        }

        public static Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
            => categoryDB.ListAsync(input);

        public static Task<Category?> GetCategoryAsync(int categoryID)
            => categoryDB.GetAsync(categoryID);

        public static async Task<int> AddCategoryAsync(Category data)
        {
            if (!IsValidCategoryData(data))
                return 0;

            data.CategoryName = data.CategoryName.Trim();

            if (!string.IsNullOrWhiteSpace(data.Description))
                data.Description = data.Description.Trim();

            return await categoryDB.AddAsync(data);
        }

        public static async Task<bool> UpdateCategoryAsync(Category data)
        {
            if (data.CategoryID <= 0)
                return false;

            if (!IsValidCategoryData(data))
                return false;

            data.CategoryName = data.CategoryName.Trim();

            if (!string.IsNullOrWhiteSpace(data.Description))
                data.Description = data.Description.Trim();

            return await categoryDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteCategoryAsync(int categoryID)
        {
            if (await categoryDB.IsUsedAsync(categoryID))
                return false;

            return await categoryDB.DeleteAsync(categoryID);
        }

        public static Task<bool> IsUsedCategoryAsync(int categoryID)
            => categoryDB.IsUsedAsync(categoryID);

        private static bool IsValidCategoryData(Category? data)
        {
            if (data == null)
                return false;

            if (string.IsNullOrWhiteSpace(data.CategoryName))
                return false;

            return true;
        }
    }
}