using SV22T1020664.DataLayers.Interfaces;
using SV22T1020664.DataLayers.SQLServer;
using SV22T1020664.Models.Catalog;
using SV22T1020664.Models.Common;

namespace SV22T1020664.BusinessLayers
{
    
    public static class CatalogDataService
    {
        private static IProductRepository productDB
            => new ProductRepository(Configuration.ConnectionString);
        private static IGenericRepository<Category> categoryDB
            => new CategoryRepository(Configuration.ConnectionString);

        #region Category

        
        public static async Task<PagedResult<Category>> ListCategoriesAsync(PaginationSearchInput input)
        {
            return await categoryDB.ListAsync(input);
        }

       
        public static async Task<Category?> GetCategoryAsync(int CategoryID)
        {
            return await categoryDB.GetAsync(CategoryID);
        }

       
        public static async Task<int> AddCategoryAsync(Category data)
        {
            if (data == null) return 0;
            if (string.IsNullOrWhiteSpace(data.CategoryName)) return 0;

            data.CategoryName = data.CategoryName.Trim();

            if (!string.IsNullOrWhiteSpace(data.Description))
                data.Description = data.Description.Trim();

            return await categoryDB.AddAsync(data);
        }

        
        public static async Task<bool> UpdateCategoryAsync(Category data)
        {
            if (data == null) return false;
            if (data.CategoryID <= 0) return false;
            if (string.IsNullOrWhiteSpace(data.CategoryName)) return false;

            data.CategoryName = data.CategoryName.Trim();

            if (!string.IsNullOrWhiteSpace(data.Description))
                data.Description = data.Description.Trim();

            return await categoryDB.UpdateAsync(data);
        }

        
        
        public static async Task<bool> DeleteCategoryAsync(int CategoryID)
        {
            if (await categoryDB.IsUsedAsync(CategoryID))
                return false;

            return await categoryDB.DeleteAsync(CategoryID);
        }

        
        public static async Task<bool> IsUsedCategoryAsync(int CategoryID)
        {
            return await categoryDB.IsUsedAsync(CategoryID);
        }

        #endregion

        #region Product

       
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
            if (data == null) return 0;
            if (string.IsNullOrWhiteSpace(data.ProductName)) return 0;
            if (string.IsNullOrWhiteSpace(data.Unit)) return 0;
            if (data.Price <= 0) return 0;
            if (data.CategoryID == null || data.CategoryID <= 0) return 0;
            if (data.SupplierID == null || data.SupplierID <= 0) return 0;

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
            if (data == null) return false;
            if (data.ProductID <= 0) return false;
            if (string.IsNullOrWhiteSpace(data.ProductName)) return false;
            if (string.IsNullOrWhiteSpace(data.Unit)) return false;
            if (data.Price <= 0) return false;
            if (data.CategoryID == null || data.CategoryID <= 0) return false;
            if (data.SupplierID == null || data.SupplierID <= 0) return false;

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
            if (await productDB.IsUsedAsync(productID))
                return false;

            return await productDB.DeleteAsync(productID);
        }

       
        public static async Task<bool> IsUsedProductAsync(int productID)
        {
            return await productDB.IsUsedAsync(productID);
        }

        #endregion

        #region ProductAttribute

       
        public static async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            return await productDB.ListAttributesAsync(productID);
        }

       
        public static async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            return await productDB.GetAttributeAsync(attributeID);
        }

        
        public static async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            if (data == null) return 0;
            if (data.ProductID <= 0) return 0;
            if (string.IsNullOrWhiteSpace(data.AttributeName)) return 0;
            if (string.IsNullOrWhiteSpace(data.AttributeValue)) return 0;

            data.AttributeName = data.AttributeName.Trim();
            data.AttributeValue = data.AttributeValue.Trim();

            return await productDB.AddAttributeAsync(data);
        }

       
        public static async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            return await productDB.UpdateAttributeAsync(data);
        }

       
        public static async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            return await productDB.DeleteAttributeAsync(attributeID);
        }

        #endregion

        #region ProductPhoto

        
        public static async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            return await productDB.ListPhotosAsync(productID);
        }

       
        public static async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            return await productDB.GetPhotoAsync(photoID);
        }

        
        public static async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            if (data == null) return 0;
            if (data.ProductID <= 0) return 0;
            if (string.IsNullOrWhiteSpace(data.Photo)) return 0;

            data.Photo = data.Photo.Trim();

            return await productDB.AddPhotoAsync(data);
        }

       
        public static async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            return await productDB.UpdatePhotoAsync(data);
        }

       
        public static async Task<bool> DeletePhotoAsync(long photoID)
        {
            return await productDB.DeletePhotoAsync(photoID);
        }

        #endregion
    }
}