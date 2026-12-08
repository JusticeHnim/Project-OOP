using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Models
{
    public class YTa: NhanVien
    {
        private string trinhDo;
        private string chungChi;

        public string TrinhDo
        {
            get { return this.trinhDo; }
            set { this.trinhDo = value; }
        }
        public string ChungChi
        {
            get { return this.chungChi; }
            set { this.chungChi = value; }
        }


        public YTa() { }
        public YTa(string maNguoi, string hoTen, DateTime ngaySinh, GioiTinh gioiTinh, string soDienThoai, string diaChi, DateTime ngayVaoLam, decimal luongCoBan, string maKhoa, string trangThai, string trinhDo, string chungChi) : base(maNguoi, hoTen, ngaySinh, gioiTinh, soDienThoai, diaChi, ngayVaoLam, luongCoBan, maKhoa, trangThai)
        {
            this.trinhDo = trinhDo;
            this.chungChi = chungChi;
        }
        ~YTa() { }


        public override decimal TinhLuong()
        {
            return LuongCoBan * 1.5;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $"\nTrình Độ: {TrinhDo}" +
                   $"\nChứng chỉ: {ChungChi}";
        }
    }
}
