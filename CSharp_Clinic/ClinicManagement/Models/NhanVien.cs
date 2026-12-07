using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Models
{
    public abstract class NhanVien : Nguoi
    {
        private decimal luongCoBan;
        private string maKhoa;
        private string trangThai;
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
        public NhanVien(string Ma, string HoTen, DateTime NgaySinh, GioiTinh GioiTinh, string SDT, string DiaChi, decimal LuongCoBan, string MaKhoa, string TrangThai) : base(Ma, HoTen, NgaySinh, GioiTinh, SDT, DiaChi)
        {
            this.luongCoBan = LuongCoBan;
            this.maKhoa = MaKhoa;
            this.trangThai = TrangThai;
        }
        public virtual decimal TinhLuong();

    }
}