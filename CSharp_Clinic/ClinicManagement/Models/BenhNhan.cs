using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

namespace CSharp_Patient.Models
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

        public BenhNhan()
        {
            
        }
        public BenhNhan(string manguoi, string hoten, GioiTinh gioitinh, DateTime ngaysinh, string sodienthoai, string diachi, string mabaohiemyte, string tiensubenh, string diung, DateTime ngaydangky) : base( manguoi, hoten, gioitinh, ngaysinh, sodienthoai, diachi)
        {
            this.maBaoHiemYTe = mabaohiemyte;
            this.tienSuBenh = tiensubenh;
            this.diUng = diung;
            this.ngayDangKy = ngaydangky;
        }

        ~BenhNhan()
        {
            
        }

    }
}