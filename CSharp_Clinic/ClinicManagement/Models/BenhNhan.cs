using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

namespace ClinicManagement.Models
{
    public class BenhNhan : Nguoi
    {
        private string maBaoHiemYTe;
        private string tienSuBenh;
        private string diUng;
        private DateTime ngayDangKy;

        public string MaBaoHiemYTe
        {
            get { return this.maBaoHiemYTe; }
            set { this.maBaoHiemYTe = value; }
        }
        public string TienSuBenh
        {
            get { return this.tienSuBenh; }
            set { this.tienSuBenh = value; }
        }
        public string DiUng
        {
            get { return this.diUng; }
            set { this.diUng = value; }
        }
        public DateTime NgayDangKy
        {
            get { return this.ngayDangKy; }
            set { this.ngayDangKy = value; }
        }

        public BenhNhan(string ma, string hoten, DateTime ngaysinh, Sex gioitinh, string sodienthoai, string diachi, string mabaohiemyte, string tiensubenh, string diung, DateTime ngaydangky) : base( ma, hoten, ngaysinh, gioitinh, sodienthoai, diachi)
        {
            this.maBaoHiemYTe = mabaohiemyte;
            this.tienSuBenh = tiensubenh;
            this.diUng = diung;
            this.ngayDangKy = ngaydangky;
        }

        ~BenhNhan()
        {
            
        }

        public override string ToString()
        {
            return $"{base.ToString()}\n" +
                   $"Mã bảo hiểm: {MaBaoHiemYTe}\n" +
                   $"Tiền sử bệnh: {TienSuBenh}\n" +
                   $"Dị ứng: {DiUng}\n" +
                   $"Ngày đăng ký: {NgayDangKy}";
        }

        //Check voi phan cong da giao
        public string HienThiThongTin()
        {
            return ToString();
        }        

        public void CapNhatThongTin(string? hoten = null, DateTime? ngaysinh = null, Sex? gioitinh = null,string? sodienthoai = null, string? diachi = null, string? mabaohiemyte = null, string? tiensubenh = null, string? diung = null)
        {
            //Doi voi nhung thong tin khong cho de trong thi su dung !string.IsNullOrWhiteSpace()
            if(!string.IsNullOrWhiteSpace(hoten)) this.HoTen = hoten;
            if(ngaysinh != null) this.NgaySinh = ngaysinh.Value;
            if(gioitinh != null) this.GioiTinh = gioitinh.Value;
            if(!string.IsNullOrWhiteSpace(sodienthoai)) this.SoDienThoai = sodienthoai;
            if(!string.IsNullOrWhiteSpace(diachi))  this.DiaChi = diachi;
            if(mabaohiemyte != null) this.MaBaoHiemYTe = mabaohiemyte;
            if(tiensubenh != null) this.TienSuBenh = tiensubenh;
            if(diung != null) this.DiUng = diung;
        }

        public void DangKyBenhNhan()
        {
            this.ngayDangKy = DateTime.Today;
        }
        //Dang sai dinh dang ngay thang nam check sua lai
    }
}