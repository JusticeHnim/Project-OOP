using TechStore.Models.Products;

namespace TechStore.Models.Orders
{
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public decimal SubTotal => (Product.Price * Quantity);

        public override string ToString() =>
            "Tên sản phẩm: " + Product.Name + " SL: " + Quantity + " giá tiền: " + SubTotal;
    }
}
