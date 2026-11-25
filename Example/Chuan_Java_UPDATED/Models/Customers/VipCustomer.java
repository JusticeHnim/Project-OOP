package TechStore.Models.Customers;

import TechStore.Interfaces.Discountable;

public class VipCustomer extends Customer implements Discountable {
    public VipCustomer(String customerId, String name, String birthDate, String address, String phone, String email) {
        super(customerId, name, birthDate, address, phone, email, "Vip");
    }
    @Override
    public double getDiscountRate(){
        return 0.1;
    }
    @Override
    public String toString(){
        return super.toString() + "\nĐược giảm giá: " + (getDiscountRate() * 100) + "%";
    }

}
