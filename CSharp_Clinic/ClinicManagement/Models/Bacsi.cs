using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Models
{
    public class BacSi: NhanVien
    {
        private string chuyenMon;
        private string soChungChiHanhNghe;
        private string hocVi;



        public string ChuyenMon
        {
            get { return this.chuyenMon; }
            set { this.chuyenMon = value; }
        }
        public string SoChungChiHanhNghe
        {
            get { return this.soChungChiHanhNghe; }
            set { this.soChungChiHanhNghe = value; }
        }
        public string HocVi
        {
            get { return this.hocVi; }
            set { this.hocVi = value; }
        }




        public BacSi() : base() { }

        public BacSi(string maNguoi, string hoTen, DateTime ngaySinh, GioiTinh gioiTinh, string soDienThoai, string diaChi, DateTime ngayVaoLam, decimal luongCoBan, string maKhoa, string trangThai, string chuyenMon,string soChungChiHanhNghe,string hocVi) : base(maNguoi, hoTen, ngaySinh, gioiTinh, soDienThoai, diaChi, ngayVaoLam, luongCoBan,maKhoa,trangThai)
        {
            this.chuyenMon = chuyenMon;
            this.soChungChiHanhNghe = soChungChiHanhNghe;
            this.hocVi = hocVi;
        }
        ~BacSi() { }

        public override string ToString()
        {
            return base.ToString() +
                   $"\nChuyên môn: {ChuyenMon}" +
                   $"\nSố chứng chỉ hành nghề: {SoChungChiHanhNghe}" +
                   $"\nHọc vị: {HocVi}";

        }

        public override decimal TinhLuong()
        {
            return LuongCoBan * 3;
        }
    }
}
