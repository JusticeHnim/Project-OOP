using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClinicManagement.Models
{
    public class PhongKham
    {
        private string maPhong;
        private string tenPhong;
        private string loaiPhong;
        private string maKhoa;
        private string trangThai;


        public string MaPhong
        {
            get { return this.maPhong; }
            set { this.maPhong = value; }
        }
        public string TenPhong
        {
            get { return this.tenPhong; }
            set { this.tenPhong = value; }
        }
        public string LoaiPhong
        {
            get { return this.loaiPhong; }
            set { this.loaiPhong = value; }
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


        public PhongKham() { }
        public PhongKham(string maPhong,string tenPhong,string loaiPhong,string maKhoa,string trangThai)
        {
            this.maPhong = maPhong;
            this.tenPhong = tenPhong;
            this.loaiPhong = loaiPhong;
            this.maKhoa = maKhoa;
            this.trangThai = trangThai;
        }
        ~PhongKham() { }

        public void CapNhatTrangThai()
        {

        }
        public bool KiemTraPhongTrong()
        {
            return this.trangThai == "Trong";
        }
    }
}