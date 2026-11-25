package TechStore.Models.Stores;

public class Store {
    private String storeId, storeName, address;
    public Store(String storeId, String storeName, String address) {
        this.storeId = storeId;
        this.storeName = storeName;
        this.address = address;
    }
    public String getStoreId() {
        return storeId;
    }
    public String getStoreName() {
        return storeName;
    }
    public String getAddress() {
        return address;
    }
    public void setStoreId(String storeId) {
        this.storeId = storeId;
    }
    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }
    public void setAddress(String address) {
        this.address = address;
    }
    @Override
    public String toString(){
        return "Mã chi nhánh: " + storeId + " Tên chi nhánh: " + storeName + " Địa chỉ: " + address;

    }

}
