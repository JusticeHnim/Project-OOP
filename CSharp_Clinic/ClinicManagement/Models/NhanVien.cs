using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Models
{
    public abstract class NhanVien : Nguoi
    {
        private DateTime ngayVaoLam;
        private decimal luongCoBan;
        private string maKhoa;
        private string trangThai;



        public DateTime NgayVaoLam
        {
            get { return this.ngayVaoLam; }
            set { this.ngayVaoLam = value; }
        }
        public decimal LuongCoBan
        {
            get { return this.luongCoBan; }
            set { this.luongCoBan = value; }
        }
        public string MaKhoa
        {
            get { return this.maKhoa; }
            set { this.maKhoa = value; }
        }
        public string TrangThai
        {
            get { return this.trangThai; }
            set { this.trangThai = value; }
        }



        public NhanVien() : base() { }
        public NhanVien(string maNguoi, string hoTen, DateTime ngaySinh,GioiTinh gioiTinh, string soDienThoai, string diaChi,DateTime ngayVaoLam, decimal luongCoBan,string maKhoa, string trangThai): base(maNguoi, hoTen, ngaySinh, gioiTinh, soDienThoai, diaChi)
        {
            this.ngayVaoLam = ngayVaoLam;
            this.luongCoBan = luongCoBan;
            this.maKhoa = maKhoa;
            this.trangThai = trangThai;
        }
        ~NhanVien() { }

        public abstract decimal TinhLuong();

        public virtual void CapNhatThongTin(string hoTen, DateTime ngaySinh, GioiTinh gioiTinh,string soDienThoai, string diaChi,decimal luongCoBan, string maKhoa, string trangThai)
        {
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            SoDienThoai = soDienThoai;
            DiaChi = diaChi;
            LuongCoBan = luongCoBan;
            MaKhoa = maKhoa;
            TrangThai = trangThai;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $"\nNgày vào làm: {NgayVaoLam:dd/MM/yyyy}" +
                   $"\nLương cơ bản: {LuongCoBan}" +
                   $"\nMã khoa: {MaKhoa}" +
                   $"\nTrạng thái: {TrangThai}";
        }

        public void HienThiThongTin()
        {
            Console.WriteLine(ToString());
        }
    }
}