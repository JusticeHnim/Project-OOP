using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;
using System.Diagnostics.CodeAnalysis;

namespace ClinicManagement.Models
{
    public class ChanDoan
    {
        //Field
        private string maChanDoan;
        private string maPhieu;
        private string trieuChung;
        private string ketQuaKham;
        private string tenBenh;
        private string ghiChu;

        //Properties
        public string MaChanDoan
        {
            get{ return this.maChanDoan; }
            set{ this.maChanDoan = value; }
        }
        public string MaPhieu
        {
            get{ return this.maPhieu; }
            set{ this.maPhieu = value; }
        }
        public string TrieuChung
        {
            get{ return this.trieuChung; }
            set{ this.trieuChung = value; }
        }
        public string KetQuaKham
        {
            get{ return this.ketQuaKham; }
            set{ this.ketQuaKham = value; }
        }
        public string TenBenh
        {
            get{ return this.tenBenh; }
            set{ this.tenBenh = value; }
        }
        public string GhiChu
        {
            get{ return this.ghiChu; }
            set{ this.ghiChu = value; }
        }

        //Constructor
        public ChanDoan(string machandoan, string maphieu, string trieuchung, string ketquakham, string tenbenh, string ghichu)
        {
            this.maChanDoan = machandoan;
            this.maPhieu = maphieu;
            this.trieuChung = trieuchung;
            this.ketQuaKham = ketquakham;
            this.tenBenh = tenbenh;
            this.ghiChu = ghichu;
        }

        //Finalizer
        ~ChanDoan()
        {
            
        }

        //Method
        public string ToString()
        {
            return $"Ma chan doan: {this.maChanDoan}\n" +
                   $"Ma phieu: {this.maPhieu}\n" +
                   $"Trieu chung: {this.trieuChung}\n" +
                   $"Ket qua kham: {this.ketQuaKham}\n" +
                   $"Ten benh: {this.tenBenh}\n" +
                   $"Ghi chu: {this.ghiChu}";
        }

        //Chuan hoa du lieu
        public void ThemChanDoan()
        {
            if(string.IsNullOrWhiteSpace(this.maChanDoan)) throw new ArgumentException("Khogn de ma chan doan trong.");
            this.maChanDoan.Trim();
            if(string.IsNullOrWhiteSpace(this.maPhieu)) throw new ArgumentException("Khong de ma phieu trong.");
            this.maPhieu.Trim();
            if(string.IsNullOrWhiteSpace(this.trieuChung)) throw new ArgumentException("Khong de thong tin trieu chung trong.");
            this.trieuChung.Trim();
            if(string.IsNullOrWhiteSpace(this.ketQuaKham)) throw new ArgumentException("Khong de ket qua kham trong.");
            this.ketQuaKham.Trim();
            if(string.IsNullOrWhiteSpace(this.tenBenh)) throw new ArgumentException("Khong de thong tin ten benh trong.");
            this.tenBenh.Trim();
            if(string.IsNullOrWhiteSpace(this.ghiChu)) this.ghiChu = "";
            else this.ghiChu.Trim();
        }

        public void CapNhatChanDoan(ChanDoan chanDoan)
        {
            if(!string.IsNullOrWhiteSpace(chanDoan.trieuChung)) this.trieuChung = chanDoan.trieuChung.Trim();
            if(!string.IsNullOrWhiteSpace(chanDoan.ketQuaKham)) this.ketQuaKham = chanDoan.ketQuaKham.Trim();
            if(!string.IsNullOrWhiteSpace(chanDoan.tenBenh)) this.tenBenh = chanDoan.tenBenh.Trim();
            if(!string.IsNullOrWhiteSpace(chanDoan.ghiChu))this.ghiChu = chanDoan.ghiChu.Trim();
        }

        public string HienThiChanDoan()
        {
            return ToString();
        }
    }
}