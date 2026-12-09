using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ClinicManagement.Models
{
    public class KhamTongQuat : DichVuKham
    {
        private string noiDungKham;

        public string NoiDungKham
        {
            get{ return this.noiDungKham; }
            set{ this.noiDungKham = value; }
        }

        public KhamTongQuat(string madichvu, string tendichvu, decimal dongia, string mota, string noidungkham) : base(madichvu, tendichvu, dongia, mota)
        {
            this.noiDungKham = noidungkham;
        }

        ~KhamTongQuat()
        {
            
        }

        public override decimal TinhPhi()
        {
            return this.DonGia;
        }
    }
}