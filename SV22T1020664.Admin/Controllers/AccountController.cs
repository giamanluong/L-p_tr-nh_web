using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using Microsoft.Data.SqlClient;
using SV22T1020664.BusinessLayers;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;


namespace SV22T1020664.Admin.Controllers
{
    public class AccountController : Controller
    {

        private readonly string _connectionString;

        public AccountController()
        {
            _connectionString = Configuration.ConnectionString;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password.Trim());

            using var connection = new SqlConnection(Configuration.ConnectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(@"
        SELECT EmployeeID, FullName, Email, RoleNames, Photo
        FROM Employees
        WHERE Email = @Email
          AND Password = @Password
          AND ISNULL(IsWorking, 1) = 1", connection);

            command.Parameters.AddWithValue("@Email", email.Trim());
            command.Parameters.AddWithValue("@Password", hashedPassword);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                ApplicationContext.SetStringData("UserId", reader["EmployeeID"].ToString()!);
                ApplicationContext.SetStringData("UserName", reader["Email"].ToString()!);
                ApplicationContext.SetStringData("DisplayName", reader["FullName"].ToString()!);
                ApplicationContext.SetStringData("RoleNames", reader["RoleNames"]?.ToString() ?? "");
                ApplicationContext.SetStringData("Photo", reader["Photo"]?.ToString() ?? "");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai email hoặc mật khẩu";
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (string.IsNullOrEmpty(ApplicationContext.GetStringData("UserId")))
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            var userId = ApplicationContext.GetStringData("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ các trường mật khẩu.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp với mật khẩu mới.";
                return View();
            }

            using var connection = new SqlConnection(Configuration.ConnectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(@"
        UPDATE Employees
        SET Password = @NewPassword
        WHERE EmployeeID = @EmployeeID
          AND Password = @OldPassword", connection);

            command.Parameters.AddWithValue("@EmployeeID", userId);
            command.Parameters.AddWithValue("@OldPassword", CryptHelper.HashMD5(oldPassword.Trim()));
            command.Parameters.AddWithValue("@NewPassword", CryptHelper.HashMD5(newPassword.Trim()));

            int result = await command.ExecuteNonQueryAsync();

            if (result > 0)
            {
                ApplicationContext.ClearAllCookies();
                TempData["Success"] = "Đổi mật khẩu thành công, vui lòng đăng nhập lại !";
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Mật khẩu cũ không đúng.";
            return View();
        }

        public IActionResult Logout()
        {
            ApplicationContext.ClearAllCookies();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Register(string userName, string displayName, string email, string password, string confirmPassword)
        {
            return RedirectToAction("Login");
        }
    }
}