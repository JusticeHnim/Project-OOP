namespace TechStore.Models.Stores
{

    public class Store
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string Address { get; set; }

        public Store(string storeId, string storeName, string address)
        {
            StoreId = storeId;
            StoreName = storeName;
            Address = address;
        }

        public override string ToString() =>
            "Mã chi nhánh: " + StoreId + " Tên chi nhánh: " + StoreName + " Địa chỉ: " + Address;
    }
}
