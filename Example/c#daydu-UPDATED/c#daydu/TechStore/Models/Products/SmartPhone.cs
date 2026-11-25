using TechStore.Interfaces;

namespace TechStore.Models.Products
{

    public class SmartPhone : Product, IReturnable
    {
        public SmartPhone(string productId, string categoryId, string name, decimal price, int stock)
            : base(productId, categoryId, name, price, stock) { }

        public override int TgBaoHanh => 12;
        public int Return => 15;

        public override string ToString() => base.ToString() + " Đổi trả: " + Return + " ngày";
    }
}
