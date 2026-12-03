using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Models
{
    public abstract class Nguoi
    {
        //fields
        private string hoTen;
        private string ma;
        private DateTime ngaySinh;
        public enum GioiTinh { Nam, Nu, Khac }
        private string soDienThoai;
        private string diaChi;
        public GioiTinh gioiTinh;

        // Properties
        public string HoTen { get => hoTen; set => hoTen = value; }
        public string Ma { get => ma; set => ma = value; }
        public DateTime NgaySinh { get => ngaySinh; set => ngaySinh = value; }
        
        public string SoDienThoai { get => soDienThoai; set => soDienThoai = value; }
        public string DiaChi { get => diaChi; set => diaChi = value; }


        // Constructor
        public Nguoi(string ma,string hoTen, DateTime ngaySinh, GioiTinh gioiTinh, string soDienThoai, string diaChi)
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
