using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
namespace ClinicManagement.Models
{

    public class NhanVienTiepNhan: NhanVien
    {
        private string quayTiepNhan;
        private string caLamViec;



        public string QuayTiepNhan
        {
            get { return this.quayTiepNhan; }
            set { this.quayTiepNhan = value; }
        }
        public string CaLamViec
        {
            get { return this.caLamViec; }
            set { this.caLamViec = value; }
        }


        public NhanVienTiepNhan() { }
        public NhanVienTiepNhan(string maNguoi, string hoTen, DateTime ngaySinh, GioiTinh gioiTinh, string soDienThoai, string diaChi, DateTime ngayVaoLam, decimal luongCoBan, string maKhoa, string trangThai,string quayTiepNhan,string caLamViec):base(maNguoi, hoTen, ngaySinh, gioiTinh, soDienThoai, diaChi, ngayVaoLam, luongCoBan, maKhoa, trangThai)
        {
            this.quayTiepNhan = quayTiepNhan;
            this.caLamViec = caLamViec;
        }
        ~NhanVienTiepNhan() { }

        
        public override decimal TinhLuong()
        {
            return LuongCoBan * 1.2;
        }
        public override string ToString()
        {
            return base.ToString()+
                   $"\nQuầy Tiếp Nhận: {QuayTiepNhan}" +
                   $"\nCa Làm Việc: {CaLamViec}";
        }

    }
}
