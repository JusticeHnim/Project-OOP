namespace TechStore.Models.Products
{

    public abstract class Product
    {
 
        public string Id { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        protected Product(string productId, string category, string name, decimal price, int stock)
        {
            Id = productId;
            Category = category;
            Name = name;
            Price = price;
            Stock = stock;
        }


        public abstract int TgBaoHanh { get; }

        public override string ToString() =>
            "Mã sp: " + Id + " Tên sản phẩm: " + Name + " Mã danh mục: " + Category +
            " Giá sp: " + Price + " Tồn kho: " + Stock + " Thời gian bảo hành: " + TgBaoHanh + " tháng";
    }
}
