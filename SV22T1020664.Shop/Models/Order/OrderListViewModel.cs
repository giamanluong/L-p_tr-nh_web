using SV22T1020664.Models.Common;
using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.Models.Order
{
    public class OrderListViewModel
    {
        public OrderSearchInput SearchInput { get; set; } = new();
        public PagedResult<OrderViewInfo> Result { get; set; } = new();
    }
}
