using System.ComponentModel.DataAnnotations;

namespace SV22T1020664.Shop.Models.Account
{
    public class ProfileViewModel
    {
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string CustomerName { get; set; } = "";

        public string ContactName { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string Province { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string Address { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";
    }
}
