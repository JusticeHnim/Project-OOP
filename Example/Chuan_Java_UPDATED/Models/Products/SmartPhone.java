package TechStore.Models.Products;

import TechStore.Interfaces.Returnable;

public class SmartPhone extends Product implements Returnable {
    public SmartPhone(String productId, String categoryId, String name, double price, int stock) {
        super(productId, categoryId, name, price, stock);
    }
    @Override
    public int getTgBaoHanh(){
        return 12;
    }
    @Override
    public int getReturn(){
        return 15;
    }
    @Override
    public String toString(){
        return super.toString() + " Đổi trả: " + getReturn() + " ngày";
    }

}
