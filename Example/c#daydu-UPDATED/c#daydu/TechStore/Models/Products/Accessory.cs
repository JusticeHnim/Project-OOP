namespace TechStore.Models.Products
{

    public class Accessory : Product
    {
        public Accessory(string productId, string categoryId, string name, decimal price, int stock)
            : base(productId, categoryId, name, price, stock) { }

        public override int TgBaoHanh => 3;

        public override string ToString() => base.ToString() + " Không áp dụng đổi trả";
    }
}
