using TechStore.Interfaces;

namespace TechStore.Models.Products
{

    public class Tablet : Product, IReturnable
    {
        public Tablet(string productId, string categoryId, string name, decimal price, int stock)
            : base(productId, categoryId, name, price, stock) { }

        public override int TgBaoHanh => 12;
        public int Return => 15;
    }
}
