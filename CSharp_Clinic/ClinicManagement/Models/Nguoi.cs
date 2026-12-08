using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClinicManagement.Models
{
    public abstract class Nguoi
    {
        
        private string hoTen;
        private string maNguoi;
        private DateTime ngaySinh;
        public enum GioiTinh { Nam, Nu, Khac }
        private GioiTinh gioiTinh;
        private string soDienThoai;
        private string diaChi;

        
        public string HoTen
        {
            get{ return this.hoTen; }
            set{this.hoTen= value; }
        }
        public string MaNguoi
        {
            get { return this.maNguoi; }
            set { this.maNguoi = value; }
        }
        public DateTime NgaySinh
        {
            get { return this.ngaySinh; }
            set { this.ngaySinh = value; }
        }
        
        public string SoDienThoai
        {
            get { return this.soDienThoai; }
            set { this.soDienThoai = value; }
        }
        public string DiaChi
        {
            get { return this.diaChi; }
            set { this.diaChi = value; }
        }
        public GioiTinh GioiTinh
        {
            get { return this.gioiTinh; }
            set { this.gioiTinh = value; }
        }

        
        public Nguoi()
        {
       
        }
        public Nguoi(string maNguoi,string hoTen, DateTime ngaySinh, GioiTinh gioiTinh, string soDienThoai, string diaChi)
        {
            this.maNguoi= maNguoi;
            this.hoTen = hoTen;
            this.ngaySinh=ngaySinh;
            this.gioiTinh=gioiTinh;
            this.soDienThoai=soDienThoai;
            this.diaChi=diaChi;
        }
        ~Nguoi() { }
        public override string ToString()
        {
            return $"Mã: {MaNguoi}\n" +
                   $"Họ tên: {HoTen}\n" +
                   $"Ngày sinh: {NgaySinh:dd/MM/yyyy}\n" +
                   $"Giới tính: {GioiTinh}\n" +
                   $"SĐT: {SoDienThoai}\n" +
                   $"Địa chỉ: {DiaChi}";
        }

    }
}
