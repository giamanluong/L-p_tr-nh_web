using SV22T1020664.DataLayers.Interfaces;
using SV22T1020664.DataLayers.SQLServer;
using SV22T1020664.Models.Catalog;
using SV22T1020664.Models.Common;

namespace SV22T1020664.BusinessLayers
{
    public static class ProductDataService
    {
        private static readonly IProductRepository productDB;

        static ProductDataService()
        {
            productDB = new ProductRepository(Configuration.ConnectionString);
        }

        public static async Task<PagedResult<Product>> ListProductsAsync(ProductSearchInput input)
        {
            return await productDB.ListAsync(input);
        }

        public static async Task<Product?> GetProductAsync(int productID)
        {
            return await productDB.GetAsync(productID);
        }

        public static async Task<int> AddProductAsync(Product data)
        {
            if (!IsValidProductData(data))
                return 0;

            data.ProductName = data.ProductName.Trim();
            data.Unit = data.Unit.Trim();

            if (!string.IsNullOrWhiteSpace(data.ProductDescription))
                data.ProductDescription = data.ProductDescription.Trim();

            if (!string.IsNullOrWhiteSpace(data.Photo))
                data.Photo = data.Photo.Trim();

            return await productDB.AddAsync(data);
        }

        public static async Task<bool> UpdateProductAsync(Product data)
        {
            if (data.ProductID <= 0)
                return false;

            if (!IsValidProductData(data))
                return false;

            data.ProductName = data.ProductName.Trim();
            data.Unit = data.Unit.Trim();

            if (!string.IsNullOrWhiteSpace(data.ProductDescription))
                data.ProductDescription = data.ProductDescription.Trim();

            if (!string.IsNullOrWhiteSpace(data.Photo))
                data.Photo = data.Photo.Trim();

            return await productDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteProductAsync(int productID)
        {
            return await productDB.DeleteAsync(productID);
        }

        public static async Task<bool> IsUsedProductAsync(int productID)
        {
            return await productDB.IsUsedAsync(productID);
        }

        /// <summary>
        /// Kiểm tra dữ liệu mặt hàng hợp lệ trước khi thêm/sửa
        /// </summary>
        private static bool IsValidProductData(Product? data)
        {
            if (data == null)
                return false;

            if (string.IsNullOrWhiteSpace(data.ProductName))
                return false;

            if (string.IsNullOrWhiteSpace(data.Unit))
                return false;

            if (data.Price <= 0)
                return false;

            if (data.CategoryID == null || data.CategoryID <= 0)
                return false;

            if (data.SupplierID == null || data.SupplierID <= 0)
                return false;

            return true;
        }
    }
}