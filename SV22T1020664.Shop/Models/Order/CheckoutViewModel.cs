using System.ComponentModel.DataAnnotations;
using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.Models.Order
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string DeliveryProvince { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = "";

        public List<OrderDetailViewInfo> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Quantity * x.SalePrice);
    }
}
