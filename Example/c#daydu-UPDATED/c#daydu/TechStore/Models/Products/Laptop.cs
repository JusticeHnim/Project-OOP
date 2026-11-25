using TechStore.Interfaces;

namespace TechStore.Models.Products
{
 
    public class Laptop : Product, IReturnable         
    {
        public Laptop(string productId, string categoryId, string name, decimal price, int stock)
            : base(productId, categoryId, name, price, stock) { }  

        public override int TgBaoHanh => 24;
        public int Return => 30;

        public override string ToString() => base.ToString() + " Sản phẩm được đổi trả: " + Return + " ngày";
    }
}
