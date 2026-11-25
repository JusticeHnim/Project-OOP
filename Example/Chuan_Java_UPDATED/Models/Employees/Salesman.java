package TechStore.Models.Employees;
public class Salesman extends Employee {
    public Salesman(String employeeId, String name, String storeId) {
        super(employeeId, name, storeId,null, "Salesman", 0.02);
    }
    public Salesman(String employeeId, String name, String storeId, String managerId) {
        super(employeeId, name, storeId, managerId, "Salesman", 0.02);
    }
    @Override
    public String toString(){
        return super.toString() + " Hoa hồng: " + (getCommissionRate() * 100) + "%";
    }
}
