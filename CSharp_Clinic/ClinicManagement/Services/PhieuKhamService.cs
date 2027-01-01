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
    public class PhieuKhamService
    {
        private readonly BenhNhanRepository benhNhanRepository;
        private readonly NhanVienRepository nhanVienRepository;
        private readonly KhoaRepository khoaRepository;
        private readonly PhongKhamRepository phongKhamRepository;
        private readonly PhieuKhamRepository phieuKhamRepository;

        public PhieuKhamService(BenhNhanRepository benhNhanRepository, NhanVienRepository nhanVienRepository, KhoaRepository khoaRepository, PhongKhamRepository phongKhamRepository, PhieuKhamRepository phieuKhamRepository)
        {
            this.benhNhanRepository = benhNhanRepository;
            this.nhanVienRepository = nhanVienRepository;
            this.khoaRepository = khoaRepository;
            this.phongKhamRepository = phongKhamRepository;
            this.phieuKhamRepository = phieuKhamRepository;
        }

        public List<PhieuKham> LayDanhSachPhieuKham()
        {
            return phieuKhamRepository.GetAll();
        }

        public void TaoPhieuKham(PhieuKham phieuKham)
        {
            if(phieuKham == null) throw new ArgumentNullException();

            /*
            if(string.IsNullOrWhiteSpace(phieuKham.MaPhieu)) throw new ArgumentException("Khong de trong ma phieu.");
            if(string.IsNullOrWhiteSpace(phieuKham.MaBenhNhan)) throw new ArgumentException("Khong de trong ma benh nhan.");
            if(string.IsNullOrWhiteSpace(phieuKham.MaBacSi)) throw new ArgumentException("Khong de trong ma bac si.");
            if(string.IsNullOrWhiteSpace(phieuKham.MaKhoa)) throw new ArgumentException("Khong de trong ma khoa.");
            if(string.IsNullOrWhiteSpace(phieuKham.MaPhong)) throw new ArgumentException("Khong de trong ma phong.");
            */
            //Kiem tra them ngay kham 

            if(!phieuKham.KiemTraThongTin()) throw new ArgumentException("Thong tin khong day du"); // ap dung IsNullOrWhiteSpace vao
            if(phieuKhamRepository.GetById(phieuKham.MaPhieu) != null) throw new InvalidOperationException("Da ton tai ma phieu nay.");
            if(benhNhanRepository.GetById(phieuKham.MaBenhNhan) == null) throw new KeyNotFoundException("Khong ton tai benh nhan.");
            if(nhanVienRepository.GetById(phieuKham.MaBacSi) is not BacSi) throw new InvalidOperationException($"Ma {phieuKham.MaBacSi} khong ton tai hoac khong phai bac si");
            if(khoaRepository.GetById(phieuKham.MaKhoa) == null) throw new KeyNotFoundException($"Ma {phieuKham.MaKhoa} khong ton tai");
            
            var phong = phongKhamRepository.GetById(phieuKham.MaPhong);
            if(phong == null) throw new KeyNotFoundException($"Khong ton tai phong kham {phieuKham.MaPhong}.");
            if(phong.MaKhoa != phieuKham.MaKhoa) throw new InvalidOperationException($"Phong {phieuKham.MaPhong} khong thuoc khoa {phieuKham.MaKhoa}.");

            phieuKham.TaoPhieuKham();
            phieuKhamRepository.Add(phieuKham);
        }

        public PhieuKham TimPhieuKham(string maPhieuKham)
        {
            if(string.IsNullOrWhiteSpace(maPhieuKham)) throw new ArgumentException("Khong de ma phieu trong.");

            string ma = maPhieuKham.Trim();
            PhieuKham phieuKham = phieuKhamRepository.GetById(ma);
            if(phieuKham == null) throw new KeyNotFoundException($"Ma {ma} khong ton tai.");
            return phieuKham;
        }

        public void CapNhatPhieuKham(PhieuKham phieuKham)
        {
            if(phieuKham == null) throw new ArgumentNullException();

            if(!phieuKham.KiemTraThongTin()) throw new ArgumentException("Thong tin khong day du"); // ap dung IsNullOrWhiteSpace vao
            if(phieuKhamRepository.GetById(phieuKham.MaPhieu) == null) throw new KeyNotFoundException($"Khong ton tai ma {phieuKham.MaPhieu}.");
            if(benhNhanRepository.GetById(phieuKham.MaBenhNhan) == null) throw new KeyNotFoundException("Khong ton tai benh nhan.");
            if(nhanVienRepository.GetById(phieuKham.MaBacSi) is not BacSi) throw new InvalidOperationException($"Ma {phieuKham.MaBacSi} khong ton tai hoac khong phai bac si");
            if(khoaRepository.GetById(phieuKham.MaKhoa) == null) throw new KeyNotFoundException($"Ma {phieuKham.MaKhoa} khong ton tai");
            
            var phong = phongKhamRepository.GetById(phieuKham.MaPhong);
            if(phong == null) throw new KeyNotFoundException($"Khong ton tai phong kham {phieuKham.MaPhong}.");
            if(phong.MaKhoa != phieuKham.MaKhoa) throw new InvalidOperationException($"Phong {phieuKham.MaPhong} khong thuoc khoa {phieuKham.MaKhoa}.");
            
            phieuKhamRepository.Update(phieuKham);
        }

        public void HuyPhieuKham(string maPhieuKham)
        {
            if(string.IsNullOrWhiteSpace(maPhieuKham)) throw new ArgumentException("Khong de ma phieu trong.");
            
            PhieuKham phieuKham = phieuKhamRepository.GetById(maPhieuKham.Trim());
            if(phieuKham == null) throw new KeyNotFoundException($"Ma {phieuKham} khong ton tai.");
            phieuKham.CapNhatTrangThai("DaHuy");
        }

        //Mot benh nhan co the co nhieu phieu kham
        public List<PhieuKham> TimPhieuTheoBenhNhan(string maBenhNhan)
        {
            if(string.IsNullOrWhiteSpace(maBenhNhan)) throw new ArgumentException("Khong de ma benh nhan trong.");

            //Khong goi getById() vi thang nay theo ma phieu khong ap dung duoc cho ma benh nhan
            string ma = maBenhNhan.Trim();
            if(benhNhanRepository.GetById(ma) == null) throw new KeyNotFoundException($"Ma {ma} khong ton tai.");
            return phieuKhamRepository.GetAll()
                .Where(p => p.MaBenhNhan == ma)
                .ToList();
        }
    }
}