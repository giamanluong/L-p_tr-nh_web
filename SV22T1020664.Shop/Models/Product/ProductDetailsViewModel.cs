using System.Collections.Generic;
using SV22T1020664.Models.Catalog;

namespace SV22T1020664.Shop.Models.Product
{
    public class ProductDetailsViewModel
    {
        public SV22T1020664.Models.Catalog.Product Item { get; set; } = new SV22T1020664.Models.Catalog.Product();
        public List<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
        public List<ProductPhoto> Photos { get; set; } = new List<ProductPhoto>();
    }
}