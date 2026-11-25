package TechStore.Models.Products;
public abstract class Product {
    private String productId, categoryId, name;
    private double price;
    private int stock;
    public Product(String productId, String categoryId, String name, double price, int stock) {
        this.productId = productId;
        this.categoryId = categoryId;
        this.name = name;
        this.price = price;
        this.stock = stock;
    }
    public String getId() {return productId;}
    public String getCategory() {
        return categoryId;
    }
    public String getName() {
        return name;
    }
    public double getPrice() {
        return price;
    }
    public int getStock() {
        return stock;
    }
    public void setProductId(String productId) {
        this.productId = productId;
    }
    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }
    public void setName(String name) {
        this.name = name;
    }
    public void setPrice(double price) {
        this.price = price;
    }
    public void setStock(int stock) {
        this.stock = stock;
    }
    public abstract int getTgBaoHanh();
    @Override
    public String toString(){
        return "Mã sp: " + productId + " Tên sản phẩm: " + name + " Mã danh mục: " + categoryId +
                " Giá sp: " + price + " Tồn kho: " + stock + " Thời gian bảo hành: " + getTgBaoHanh() + " tháng";
    }

}
