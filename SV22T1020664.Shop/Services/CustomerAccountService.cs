using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020664.Models.Partner;

namespace SV22T1020664.Shop.Services
{
    public class CustomerAccountService
    {
        private readonly string _connectionString;

        public CustomerAccountService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("LiteCommerceDB") ?? "";
        }

        public async Task<Customer?> AuthorizeAsync(string email, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked, Password
FROM Customers
WHERE Email = @email AND Password = @password AND IsLocked = 0";
            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { email = email.Trim(), password });
        }

        public async Task<Customer?> GetCustomerAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked, Password
FROM Customers
WHERE CustomerID = @customerID";
            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { customerID });
        }

        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
SELECT CustomerID, CustomerName, ContactName, Province, Address, Phone, Email, IsLocked, Password
FROM Customers
WHERE Email = @email";
            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { email = email.Trim() });
        }

        public async Task<int> RegisterAsync(Customer customer)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
INSERT INTO Customers(CustomerName, ContactName, Province, Address, Phone, Email, IsLocked, Password)
VALUES(@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, 0, @Password);
SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, customer);
        }

        public async Task<bool> UpdateProfileAsync(Customer customer)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
UPDATE Customers
SET CustomerName = @CustomerName,
    ContactName = @ContactName,
    Province = @Province,
    Address = @Address,
    Phone = @Phone,
    Email = @Email
WHERE CustomerID = @CustomerID";
            return await connection.ExecuteAsync(sql, customer) > 0;
        }

        public async Task<bool> ChangePasswordAsync(int customerID, string currentPassword, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
UPDATE Customers
SET Password = @newPassword
WHERE CustomerID = @customerID AND Password = @currentPassword";
            return await connection.ExecuteAsync(sql, new { customerID, currentPassword, newPassword }) > 0;
        }
    }
}
