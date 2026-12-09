using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ClinicManagement.Models
{
    public class PhieuKham
    {
        private string maPhieu;
        private string maBenhNhan;
        private string maBacSi;
        private string maKhoa;
        private string maPhong;
        private DateTime ngayKham;
        private string lyDoKham;
        private string trangThai;

        public string MaPhieu
        {
            get{ return this.maPhieu; }
            set{ this.maPhieu = value; }
        }
        public string MaBenhNhan
        {
            get{ return this.maBenhNhan; }
            set{ this.maBenhNhan = value; }
        }
        public string MaBacSi
        {
            get{ return this.maBacSi; }
            set{ this.maBacSi = value; }
        }
        public string MaKhoa
        {
            get{ return this.maKhoa; }
            set{ this.maKhoa = value; }
        }
        public string MaPhong
        {
            get{ return this.maPhong; }
            set{ this.maPhong = value; }
        }
        public DateTime NgayKham
        {
            get{ return this.ngayKham; }
            set{ this.ngayKham = value; }
        }
        public string LyDoKham
        {
            get{ return this.lyDoKham;}
            set{ this.lyDoKham = value; }
        }
        public string TrangThai
        {
            get{ return this.trangThai; }
            set{ this.trangThai = value; }
        }

        public PhieuKham(string maphieu, string mabenhnhan, string mabacsi, string makhoa, string maphong, DateTime ngaykham, string lydokham, string trangthai)
        {
            this.maPhieu = maphieu;
            this.maBenhNhan = mabenhnhan;
            this.maBacSi = mabacsi;
            this.maKhoa = makhoa;
            this.maPhong = maphong;
            this.ngayKham = ngaykham;
            this.lyDoKham = lydokham;
            this.trangThai = trangthai;
        }

        ~PhieuKham()
        {
            
        }

        public string ToString()
        {
            return $"Ma phieu: {this.maPhieu}\n" +
                   $"Ma benh nhan: {this.maBenhNhan}\n" +
                   $"Ma bac si: {this.maBacSi}\n" +
                   $"Ma khoa: {this.maKhoa}\n" +
                   $"Ma phong: {this.maPhong}\n" +
                   $"Ngay kham: {this.ngayKham}\n" +
                   $"Ly do kham: {this.lyDoKham}\n" +
                   $"Trang thai: {this.trangThai}\n";
        }
        // Xem xet
        public void TaoPhieuKham()
        {
            this.maPhieu = "";
            this.maBenhNhan = "";
            this.maBacSi = "";
            this.maKhoa = "";
            this.maPhong = "";
            this.ngayKham = DateTime.Today;
            this.lyDoKham = "";
            this.trangThai = "ChoKham";
        }

        public void CapNhatTrangThai(string moi)
        {
            if(moi == "ChoKham" || moi == "DangKham" || moi == "DaKham" || moi == "DaHuy") this.trangThai = moi;
        }

        public bool KiemTraThongTin()
        {
            if(this.maPhieu == "" || this.maBenhNhan == "" || 
               this.maBacSi == "" || this.maKhoa == "" || 
               this.maPhong == "" || this.lyDoKham == "")
                return false;// || con thieu ngayKham)
            return true;
        }
    }
}