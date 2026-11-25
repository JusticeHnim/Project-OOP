namespace TechStore.Models.Customers
{

    public abstract class Customer
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string BirthDate { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }

        protected Customer(string customerId, string name, string birthDate, string address,
                           string phone, string email, string type)
        {
            Id = customerId;
            Name = name;
            BirthDate = birthDate;
            Address = address;
            Phone = phone;
            Email = email;
            Type = type;
        }

        public void ChuanHoaTen()
        {
            string[] a = Name.ToLower().Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            string res = "";
            foreach (string x in a)
            {
                res += char.ToUpper(x[0]);
                for (int i = 1; i < x.Length; i++)
                {
                    res += x[i];
                }
                res += " ";
            }
            Name = res.Trim();
        }

        public void ChuaHoaNgaySinh()
        {
            string[] a = BirthDate.Split('/');
            BirthDate = string.Format("{0:00}/{1:00}/{2:0000}", int.Parse(a[0]), int.Parse(a[1]), int.Parse(a[2]));
        }

        public override string ToString() =>
            "Mã Khách Hàng: " + Id + " Họ và Tên: " + Name + " Ngày sinh: " + BirthDate +
            " Địa chỉ: " + Address + " Số điện thoại: " + Phone + " Mail: " + Email +
            " Khách hàng: " + Type;
    }
}
