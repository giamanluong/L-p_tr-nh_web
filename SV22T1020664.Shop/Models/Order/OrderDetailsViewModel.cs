using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.Models.Order
{
    public class OrderDetailsViewModel
    {
        public OrderViewInfo Order { get; set; } = new();
        public List<OrderDetailViewInfo> Details { get; set; } = new();
    }
}
