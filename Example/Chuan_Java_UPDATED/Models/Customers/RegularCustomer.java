package TechStore.Models.Customers;

public class RegularCustomer extends Customer{
    public RegularCustomer(String customerId, String name, String birthDate, String address, String phone, String email) {
        super(customerId, name, birthDate, address, phone, email, "Regular");
    }
    @Override
    public String toString(){
        return super.toString() + " ";
    }
}
