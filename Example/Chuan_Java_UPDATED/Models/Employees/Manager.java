package TechStore.Models.Employees;

public class Manager extends Employee {
    public Manager(String employeeId, String name, String storeId) {
        super(employeeId, name, storeId, null, "Manager", 0.05);
    }
    @Override
    public String toString(){
        return super.toString() + " Hoa hồng: " + (getCommissionRate() * 100) + "%";
    }
}
