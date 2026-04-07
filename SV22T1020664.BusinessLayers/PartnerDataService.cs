using SV22T1020664.BusinessLayers;
using SV22T1020664.DataLayers.Interfaces;
using SV22T1020664.DataLayers.SQLServer;
using SV22T1020664.Models.Common;
using SV22T1020664.Models.Partner;

public static class PartnerDataService
{
    private static IGenericRepository<Supplier> supplierDB
        => new SupplierRepository(Configuration.ConnectionString);
    private static ICustomerRepository customerDB
        => new CustomerRepository(Configuration.ConnectionString);
    private static IGenericRepository<Shipper> shipperDB
        => new ShipperRepository(Configuration.ConnectionString);

    #region Supplier

    public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
    {
        return await supplierDB.ListAsync(input);
    }

    public static async Task<Supplier?> GetSupplierAsync(int supplierID)
    {
        return await supplierDB.GetAsync(supplierID);
    }

    public static async Task<int> AddSupplierAsync(Supplier data)
    {
        if (!IsValidSupplierData(data))
            return 0;

        NormalizeSupplierData(data);
        return await supplierDB.AddAsync(data);
    }

    public static async Task<bool> UpdateSupplierAsync(Supplier data)
    {
        if (data.SupplierID <= 0)
            return false;

        if (!IsValidSupplierData(data))
            return false;

        NormalizeSupplierData(data);
        return await supplierDB.UpdateAsync(data);
    }

    public static async Task<bool> DeleteSupplierAsync(int supplierID)
    {
        if (await supplierDB.IsUsedAsync(supplierID))
            return false;

        return await supplierDB.DeleteAsync(supplierID);
    }

    public static async Task<bool> IsUsedSupplierAsync(int supplierID)
    {
        return await supplierDB.IsUsedAsync(supplierID);
    }

    #endregion

    #region Customer

    public static async Task<PagedResult<Customer>> ListCustomersAsync(PaginationSearchInput input)
    {
        return await customerDB.ListAsync(input);
    }

    public static async Task<Customer?> GetCustomerAsync(int customerID)
    {
        return await customerDB.GetAsync(customerID);
    }

    public static async Task<int> AddCustomerAsync(Customer data)
    {
        if (!IsValidCustomerData(data))
            return 0;

        NormalizeCustomerData(data);
        return await customerDB.AddAsync(data);
    }

    public static async Task<bool> UpdateCustomerAsync(Customer data)
    {
        if (data.CustomerID <= 0)
            return false;

        if (!IsValidCustomerData(data))
            return false;

        NormalizeCustomerData(data);
        return await customerDB.UpdateAsync(data);
    }

    public static async Task<bool> DeleteCustomerAsync(int customerID)
    {
        if (await customerDB.IsUsedAsync(customerID))
            return false;

        return await customerDB.DeleteAsync(customerID);
    }

    public static async Task<bool> IsUsedCustomerAsync(int customerID)
    {
        return await customerDB.IsUsedAsync(customerID);
    }

    public static async Task<bool> ValidatelCustomerEmailAsync(string email, int customerID = 0)
    {
        return await customerDB.ValidateEmailAsync(email, customerID);
    }

    public static async Task<Customer?> GetCustomerByEmailAsync(string email)
    {
        var input = new PaginationSearchInput()
        {
            Page = 1,
            PageSize = 1,
            SearchValue = email
        };
        var result = await customerDB.ListAsync(input);
        return result.DataItems.FirstOrDefault(c => c.Email.ToLower() == email.ToLower());
    }

    #endregion

    #region Shipper

    public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
    {
        return await shipperDB.ListAsync(input);
    }

    public static async Task<Shipper?> GetShipperAsync(int shipperID)
    {
        return await shipperDB.GetAsync(shipperID);
    }

    public static async Task<int> AddShipperAsync(Shipper data)
    {
        if (!IsValidShipperData(data))
            return 0;

        NormalizeShipperData(data);
        return await shipperDB.AddAsync(data);
    }

    public static async Task<bool> UpdateShipperAsync(Shipper data)
    {
        if (data.ShipperID <= 0)
            return false;

        if (!IsValidShipperData(data))
            return false;

        NormalizeShipperData(data);
        return await shipperDB.UpdateAsync(data);
    }

    public static async Task<bool> DeleteShipperAsync(int shipperID)
    {
        if (await shipperDB.IsUsedAsync(shipperID))
            return false;

        return await shipperDB.DeleteAsync(shipperID);
    }

    public static async Task<bool> IsUsedShipperAsync(int shipperID)
    {
        return await shipperDB.IsUsedAsync(shipperID);
    }

    #endregion

    #region Validate + Normalize

    private static bool IsValidSupplierData(Supplier? data)
    {
        if (data == null)
            return false;

        if (string.IsNullOrWhiteSpace(data.SupplierName))
            return false;

        if (string.IsNullOrWhiteSpace(data.ContactName))
            return false;

        return true;
    }

    private static void NormalizeSupplierData(Supplier data)
    {
        data.SupplierName = data.SupplierName.Trim();
        data.ContactName = data.ContactName.Trim();

        if (!string.IsNullOrWhiteSpace(data.Province))
            data.Province = data.Province.Trim();

        if (!string.IsNullOrWhiteSpace(data.Address))
            data.Address = data.Address.Trim();

        if (!string.IsNullOrWhiteSpace(data.Phone))
            data.Phone = data.Phone.Trim();

        if (!string.IsNullOrWhiteSpace(data.Email))
            data.Email = data.Email.Trim();
    }

    private static bool IsValidCustomerData(Customer? data)
    {
        if (data == null)
            return false;

        if (string.IsNullOrWhiteSpace(data.CustomerName))
            return false;

        if (string.IsNullOrWhiteSpace(data.ContactName))
            return false;

        if (string.IsNullOrWhiteSpace(data.Email))
            return false;

        return true;
    }

    private static void NormalizeCustomerData(Customer data)
    {
        data.CustomerName = data.CustomerName.Trim();
        data.ContactName = data.ContactName.Trim();
        data.Email = data.Email.Trim();

        if (!string.IsNullOrWhiteSpace(data.Province))
            data.Province = data.Province.Trim();

        if (!string.IsNullOrWhiteSpace(data.Address))
            data.Address = data.Address.Trim();

        if (!string.IsNullOrWhiteSpace(data.Phone))
            data.Phone = data.Phone.Trim();

        if (!string.IsNullOrWhiteSpace(data.Password))
            data.Password = data.Password.Trim();

        if (!string.IsNullOrWhiteSpace(data.Photo))
            data.Photo = data.Photo.Trim();
    }

    private static bool IsValidShipperData(Shipper? data)
    {
        if (data == null)
            return false;

        if (string.IsNullOrWhiteSpace(data.ShipperName))
            return false;

        return true;
    }

    private static void NormalizeShipperData(Shipper data)
    {
        data.ShipperName = data.ShipperName.Trim();

        if (!string.IsNullOrWhiteSpace(data.Phone))
            data.Phone = data.Phone.Trim();
    }

    #endregion
}