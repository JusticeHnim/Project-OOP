using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

namespace ClinicManagement.Models
{
    public abstract class DichVuKham
    {
        private string maDichVu;
        private string tenDichVu;
        private decimal donGia;
        private string moTa;

        public string MaDichVu
        {
            get{ return this.maDichVu; }
            set{ this.maDichVu = value; }
        }
        public string TenDichVu
        {
            get{ return this.tenDichVu; }
            set{ this.tenDichVu = value; }
        }
        public decimal DonGia
        {
            get{ return this.donGia; }
            set{ this.donGia = value; }
        }
        public string MoTa
        {
            get{ return this.moTa; }
            set{ this.moTa = value; }
        }

        public DichVuKham(string madichvu, string tendichvu, decimal dongia, string mota)
        {
            this.maDichVu = madichvu;
            this.tenDichVu = tendichvu;
            this.donGia = dongia;
            this.moTa = mota;
        }

        ~DichVuKham()
        {
            
        }

        public override string ToString()
        {
            return $"Mã dịch vụ: {this.maDichVu}\n" +
                   $"Tên dịch vụ: {this.tenDichVu}\n" +
                   $"Đơn giá: {this.donGia}\n" +
                   $"Mô tả: {this.moTa}";
        }

        public abstract decimal TinhPhi();
    }
}