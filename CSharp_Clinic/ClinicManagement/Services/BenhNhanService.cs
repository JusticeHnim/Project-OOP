using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Models;
using ClinicManagement.Repositories;
using ClinicManagement.Utils;
using ClinicManagement.Interfaces;
using System.Runtime.Serialization;

namespace ClinicManagement.Services
{
    public class BenhNhanService
    {
        private readonly BenhNhanRepository benhNhanRepository;
        private readonly PhieuKhamRepository phieuKhamRepository;

        public BenhNhanService(BenhNhanRepository benhNhanRepository, PhieuKhamRepository phieuKhamRepository)
        {
            this.benhNhanRepository = benhNhanRepository;
            this.phieuKhamRepository = phieuKhamRepository;
        }
        public List<BenhNhan> LayDanhSachBenhNhan()
        {
            return benhNhanRepository.GetAll();
        }

        public BenhNhan TimBenhNhan(string maBenhNhan)
        {
            // Kiem tra ma benh nhan xem co trong hay toan khoang trang khong
            if(string.IsNullOrWhiteSpace(maBenhNhan)) throw new ArgumentException("Khong de ma benh nhan trong.");

            BenhNhan benhnhan = benhNhanRepository.GetById(maBenhNhan.Trim());
            // Quang loi khi khong thay benh nhan
            if(benhnhan == null) throw new KeyNotFoundException($"Khong tim thay benh nhan co ma {maBenhNhan}.");
            return benhnhan;
        }

        public void ThemBenhNhan(BenhNhan benhNhan)
        {
            // Kiem tra co ton tai doi tuong benh nhan nay khong
            if(benhNhan == null) throw new ArgumentNullException();
            // Kiem tra ma va ho ten co bi de trong khong
            if(string.IsNullOrWhiteSpace(benhNhan.MaNguoi) || string.IsNullOrWhiteSpace(benhNhan.HoTen)) throw new ArgumentException("Ma hoac ho ten benh nhan khong duoc de trong.");
            // Kiem tra xem da co ma nay ton tai hay chua
            if(benhNhanRepository.GetById(benhNhan.MaNguoi) != null) throw new InvalidOperationException("Da ton tai benh nhan nay");
            benhNhanRepository.Add(benhNhan);
        }

        public void CapNhatBenhNhan(string maBenhNhan, string? hoten = null, DateTime? ngaysinh = null, Nguoi.Sex? gioitinh = null,string? sodienthoai = null, string? diachi = null, string? mabaohiemyte = null, string? tiensubenh = null, string? diung = null)
        {
            if(string.IsNullOrWhiteSpace(maBenhNhan)) throw new ArgumentException("Khong de ma benh nhan trong.");
            
            BenhNhan benhnhan = benhNhanRepository.GetById(maBenhNhan.Trim());
            if(benhnhan == null) throw new KeyNotFoundException($"Khong tim thay benh nhan co ma {maBenhNhan}.");

            if(ngaysinh.HasValue && ngaysinh.Value > DateTime.Today) throw new ArgumentException("Ngay sinh khong hop le.");
            if(hoten != null && string.IsNullOrWhiteSpace(hoten)) throw new ArgumentException("Ho ten khong hop le");
            if(sodienthoai != null && string.IsNullOrWhiteSpace(sodienthoai)) throw new ArgumentException("So dien thoai khong hop le");
            if(diachi != null && string.IsNullOrWhiteSpace(diachi)) throw new ArgumentException("Dia chi khong hop le");
            benhnhan.CapNhatThongTin(hoten, ngaysinh, gioitinh, sodienthoai, diachi, mabaohiemyte, tiensubenh, diung);
            
            benhNhanRepository.Update(benhnhan);
        }

        public void XoaBenhNhan(string maBenhNhan)
        {
            if(string.IsNullOrWhiteSpace(maBenhNhan)) throw new ArgumentException("Khong de ma benh nhan trong");
            
            string ma = maBenhNhan.Trim();
            BenhNhan benhnhan = benhNhanRepository.GetById(ma);
            if(benhnhan == null) throw new KeyNotFoundException($"Khong tim thay benh nhan co ma {maBenhNhan}.");

            // Check xem benh nhan co phieu kham khong, neu co thi khong xoa
            List<PhieuKham> DSPK = phieuKhamRepository.GetAll();
            foreach(PhieuKham pk in DSPK)
            {
                if(pk.MaBenhNhan == ma) throw new InvalidOperationException("Ton tai phieu kham.");
            }
            benhNhanRepository.Delete(ma);
        }

        public void DangKyBenhNhan(BenhNhan benhNhan)
        {
            if(benhNhan == null) throw new ArgumentNullException();
            benhNhan.DangKyBenhNhan();
            ThemBenhNhan(benhNhan);
        }
    }
}