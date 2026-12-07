using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClinicManagement.Models
{
    public abstract class Nguoi
    {
        //fields
        private string hoTen;
        private string ma;
        private DateTime ngaySinh;
        public enum Sex { Nam, Nu, Khac }
        private Sex gioiTinh;
        private string soDienThoai;
        private string diaChi;

        // Properties
        public string HoTen
        {
            get{ return this.hoTen; }
            set{this.hoTen= value; }
        }
        public string Ma
        {
            get { return this.ma; }
            set { this.ma = value; }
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
        public Sex GioiTinh
        {
            get { return this.gioiTinh; }
            set { this.gioiTinh = value; }
        }

        // Constructor
        public Nguoi(string ma,string hoTen, DateTime ngaySinh, Sex gioiTinh, string soDienThoai, string diaChi)
        {
            this.ma= ma;
            this.hoTen = hoTen;
            this.ngaySinh=ngaySinh;
            this.gioiTinh=gioiTinh;
            this.soDienThoai=soDienThoai;
            this.diaChi=diaChi;
        }
     public override string ToString()
        {
            return $"Mã: {Ma}\n" +
                   $"Họ tên: {HoTen}\n" +
                   $"Ngày sinh: {NgaySinh:dd/MM/yyyy}\n" +
                   $"Giới tính: {gioiTinh}\n" +
                   $"SĐT: {SoDienThoai}\n" +
                   $"Địa chỉ: {DiaChi}";

        }
    }
}
