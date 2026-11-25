package TechStore.Models.Products;

import TechStore.Interfaces.Returnable;

public class Laptop extends Product implements Returnable {
    public Laptop(String productId, String categoryId, String name, double price, int stock) {
        super(productId, categoryId, name, price, stock);
    }
    @Override
    public int getTgBaoHanh(){
        return 24;
    }
    @Override
    public int getReturn(){
        return 30;
    }
    @Override
    public String toString(){
        return super.toString() + " Sản phẩm được đổi trả: " + getReturn() + " ngày";
    }

}
