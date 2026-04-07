using SV22T1020664.Models.Partner;
using SV22T1020664.Models.Sales;

namespace SV22T1020664.Shop.AppCodes
{
    public static class ShopContext
    {
        private const string CUSTOMER = "Shop.Customer";
        private const string CART = "Shop.Cart";

        public static bool IsAuthenticated => CurrentCustomer != null;

        public static Customer? CurrentCustomer => ApplicationContext.GetSessionData<Customer>(CUSTOMER);

        public static void SetCustomer(Customer customer)
        {
            ApplicationContext.SetSessionData(CUSTOMER, customer);
        }

        public static void ClearCustomer()
        {
            ApplicationContext.RemoveData(CUSTOMER);
        }

        public static List<OrderDetailViewInfo> GetCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        public static void SaveCart(List<OrderDetailViewInfo> cart)
        {
            ApplicationContext.SetSessionData(CART, cart);
        }

        public static void AddToCart(OrderDetailViewInfo item)
        {
            var cart = GetCart();
            var existed = cart.FirstOrDefault(x => x.ProductID == item.ProductID);
            if (existed == null)
                cart.Add(item);
            else
                existed.Quantity += item.Quantity;
            SaveCart(cart);
        }

        public static void UpdateCart(int productID, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);
            if (item == null) return;

            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;

            SaveCart(cart);
        }

        public static void RemoveFromCart(int productID)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductID == productID);
            SaveCart(cart);
        }

        public static void ClearCart()
        {
            SaveCart(new List<OrderDetailViewInfo>());
        }

        public static void Logout()
        {
            ClearCustomer();
            ClearCart();
        }
    }
}