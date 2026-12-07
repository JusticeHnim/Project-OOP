using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClinicManagement.Models
{
    public class Khoa
    {
        private string maKhoa;
        private string tenKhoa;
        private string moTa;
        private string soDienThoai;


        public string MaKhoa
        {
            get { return this.maKhoa; }
            set { this.maKhoa = value; }
        } 
        public string TenKhoa
        {
            get { return this.tenKhoa; }
            set { this.tenKhoa = value; }
        }
        public string MoTa
        {
            get { return this.moTa; }
            set { this.moTa = value; }
        }
        public string SoDienThoai
        {
            get { return this.soDienThoai; }
            set { this.soDienThoai = value; }
        }



        public Khoa() { }
        public Khoa(string maKhoa,string tenKhoa,string moTa,string soDienThoai)
        {
            this.maKhoa = maKhoa;
            this.tenKhoa = tenKhoa;
            this.moTa = moTa;
            this.soDienThoai = soDienThoai;
        }
        ~Khoa() { }



        public virtual void CapNhatThongTin(string tenKhoa,string moTa,string soDienThoai)
        {
            this.tenKhoa = tenKhoa;
            this.moTa = moTa;
            this.soDienThoai = soDienThoai;
        }

        public string ToString()
        {
            return $"Mã Khoa: {MaKhoa}\n" +
                   $"Tên Khoa: {TenKhoa}\n" +
                   $"Mô Tả: {MoTa}\n" +
                   $"Giới tính: {GioiTinh}\n" +
                   $"SĐT: {SoDienThoai}\n";
        }
    }
}