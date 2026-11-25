package TechStore.Models.Products;
public class Accessory extends Product{
    public Accessory(String productId, String categoryId, String name, double price, int stock) {
        super(productId, categoryId, name, price, stock);
    }
    @Override
    public int getTgBaoHanh(){
        return 3;
    }
    @Override
    public String toString(){
        return super.toString() + " Không áp dụng đổi trả";
    }

}
