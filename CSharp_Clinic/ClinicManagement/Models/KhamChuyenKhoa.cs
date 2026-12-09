using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ClinicManagement.Models
{
    public class KhamChuyenKhoa : DichVuKham
    {
        private string maKhoa;
        private string chuyenKhoa;

        public string MaKhoa
        {
            get{ return this.maKhoa; }
            set{ this.maKhoa = value; }
        }
        public string ChuyenKhoa
        {
            get{ return this.chuyenKhoa; }
            set{ this.chuyenKhoa = value; }
        }

        public KhamChuyenKhoa(string madichvu, string tendichvu, decimal dongia, string mota, string makhoa, string chuyenkhoa) : base(madichvu, tendichvu, dongia, mota)
        {
            this.maKhoa = makhoa;
            this.chuyenKhoa = chuyenkhoa;
        }

        ~KhamChuyenKhoa()
        {
            
        }

        public override decimal TinhPhi()
        {
            return this.DonGia * 1.5m;
        }
    }
}