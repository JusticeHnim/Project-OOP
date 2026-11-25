package TechStore.Models.Employees;

public abstract class Employee {
    private String employeeId, name, storeId, managerId, role;
    private double commissionRate;
    public Employee(String employeeId, String name, String storeId, String managerId, String role, double commissionRate) {
        this.employeeId = employeeId;
        this.name = name;
        this.storeId = storeId;
        this.managerId = managerId;
        this.role = role;
        this.commissionRate = commissionRate;
    }
    public String getEmployeeId() {
        return employeeId;
    }

    public String getName() {
        return name;
    }

    public String getStoreId() {
        return storeId;
    }

    public String getManagerId() {
        return managerId;
    }

    public String getRole() {
        return role;
    }
    public double getCommissionRate() {
        return commissionRate;
    }

    public void setEmployeeId(String employeeId) {
        this.employeeId = employeeId;
    }

    public void setName(String name) {
        this.name = name;
    }

    public void setStoreId(String storeId) {
        this.storeId = storeId;
    }

    public void setManagerId(String managerId) {
        this.managerId = managerId;
    }

    public void setRole(String role) {
        this.role = role;
    }

    public void setCommissionRate(double commissionRate) {
        this.commissionRate = commissionRate;
    }
    public void chuanHoaTen(){
        String [] a = name.toLowerCase().trim().split("\\s+");
        String res = "";
        for (String x:a){
            res += Character.toUpperCase(x.charAt(0));
            for (int i = 1; i < x.length(); i++){
                res += x.charAt(i);
            }
            res += " ";
        }
        name = res.trim();
    }

    @Override
    public String toString(){
        return "Mã nv: " + employeeId + " Tên nv: " + name + " Chức vụ: " + role +
                " Chi nhánh: " + storeId +
                " Quản lý bởi: " + (managerId != null ? managerId : "Không có");
    }

}
