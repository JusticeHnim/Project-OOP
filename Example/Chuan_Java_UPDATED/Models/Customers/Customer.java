package TechStore.Models.Customers;
public abstract class Customer {
    private String customerId, name, birthDate, address, phone, email, type;
    public Customer(String customerId, String name, String birthDate, String address, String phone, String email, String type) {
        this.customerId = customerId;
        this.name = name;
        this.birthDate = birthDate;
        this.address = address;
        this.phone = phone;
        this.email = email;
        this.type = type;
    }
    public String getId() {
        return customerId;
    }
    public String getName() {
        return name;
    }
    public String getBirthDate() {
        return birthDate;
    }
    public String getAddress() {
        return address;
    }
    public String getPhone() {
        return phone;
    }
    public String getEmail() {
        return email;
    }
    public String getType() {
        return type;
    }
    public void setCustomerId(String customerId) {
        this.customerId = customerId;
    }
    public void setName(String name) {
        this.name = name;
    }
    public void setBirthDate(String birthDate) {
        this.birthDate = birthDate;
    }
    public void setAddress(String address) {
        this.address = address;
    }
    public void setPhone(String phone) {
        this.phone = phone;
    }
    public void setEmail(String email) {
        this.email = email;
    }
    public void setType(String type) {
        this.type = type;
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
    public void chuaHoaNgaySinh() {
        String[] a = birthDate.split("/");
        birthDate = String.format("%02d/%02d/%04d", Integer.parseInt(a[0]), Integer.parseInt(a[1]), Integer.parseInt(a[2]));
    }
    @Override
    public String toString(){
        return "Mã Khách Hàng: " + customerId + " Họ và Tên: " + name + " Ngày sinh: " + birthDate +
                " Địa chỉ: " + address + " Số điện thoại: " + phone + " Mail: " + email +
                " Khách hàng: " + type;
    }
}
