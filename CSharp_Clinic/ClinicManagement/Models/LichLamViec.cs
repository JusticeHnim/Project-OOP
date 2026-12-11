using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClinicManagement.Models
{
    public class LichLamViec
    {
        private string maLich;
        private string maNhanVien;
        private string maPhong;
        private DateTime ngayLam;
        private TimeSpan gioBatDau;
        private TimeSpan gioKetThuc;
        private string caLam;
        private string trangThai;


        
        public string MaLich
        {
            get { return this.maLich; }
            set { this.maLich = value; }
        }
        public string MaNhanVien
        {
            get { return this.maNhanVien; }
            set { this.maNhanVien = value; }
        }
        public string MaPhong
        {
            get { return this.maPhong; }
            set { this.maPhong = value; }
        }
        public DateTime NgayLam
        {
            get { return this.ngayLam; }
            set { this.ngayLam = value; }
        }
        public TimeSpan GioBatDau
        {
            get { return this.gioBatDau; }
            set { this.gioBatDau = value; }
        }
        public TimeSpan GioKetThuc
        {
            get { return this.gioKetThuc; }
            set { this.gioKetThuc = value; }
        }
        public string CaLam
        {
            get { return this.caLam; }
            set { this.caLam = value; }
        }
        public string TrangThai
        {
            get { return this.trangThai; }
            set { this.trangThai = value; }
        }



        public LichLamViec() { }
        public LichLamViec(string maLich,string maNhanVien, string maPhong, DateTime ngayLam, TimeSpan gioBatDau, TimeSpan gioKetThuc, string caLam, string trangThai)
        {
            this.maLich = maLich;
            this.maNhanVien = maNhanVien;
            this.maPhong = maPhong;
            this.ngayLam = ngayLam;
            this.gioBatDau = gioBatDau;
            this.gioKetThuc = gioKetThuc;
            this.caLam = caLam;
            this.trangThai = trangThai;
        }
        ~LichLamViec() { }


        public bool KiemTraHopLe()
        {
            return !string.IsNullOrWhiteSpace(this.maNhanVien) && !string.IsNullOrWhiteSpace(this.maPhong) && this.gioKetThuc > this.gioBatDau;
        }

        public bool KiemTraTrungLich(LichLamViec lichKhac)
        {
            if (lichKhac == null) return false;
            if (this.maLich == lichKhac.maLich) return false;             
            if (this.ngayLam.Date != lichKhac.ngayLam.Date) return false; 
            bool chongGio = this.gioBatDau < lichKhac.gioKetThuc && lichKhac.gioBatDau < this.gioKetThuc;
            bool cungNguoi = this.maNhanVien == lichKhac.maNhanVien;
            bool cungPhong = this.maPhong == lichKhac.maPhong;
            return chongGio && (cungNguoi || cungPhong);
        }

        public void CapNhatLich(string maNhanVien,string maPhong,DateTime ngayLam,TimeSpan gioBatDau,TimeSpan gioKetThuc, string caLam, string trangThai)
        {
            this.maNhanVien = maNhanVien;
            this.maPhong = maPhong;
            this.ngayLam = ngayLam;
            this.gioBatDau = gioBatDau;
            this.gioKetThuc = gioKetThuc;
            this.caLam = caLam;
            this.trangThai = trangThai;
        }

        public override string ToString()
        {
            return $"Mã Lịch: {MaLich}\n" +
                   $"Mã Nhân Viên: {MaNhanVien}\n" +
                   $"Mã Phòng: {MaPhong}\n" +
                   $"Ngày Làm: {NgayLam.ToShortDateString()}\n" +
                   $"Giờ Bắt Đầu: {GioBatDau}\n" +
                   $"Giờ Kết Thúc: {GioKetThuc}\n" +
                   $"Ca Làm: {CaLam}\n" +
                   $"Trạng Thái: {TrangThai}\n";
        }
    }
}