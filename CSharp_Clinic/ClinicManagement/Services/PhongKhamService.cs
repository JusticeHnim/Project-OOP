using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Repositories;

namespace ClinicManagement.Services
{
    public class PhongKhamService
    {
        private PhongKhamRepository phongRepo;
        private KhoaRepository khoaRepo;
        private LichLamViecRepository lichRepo;

        public PhongKhamService(PhongKhamRepository phongRepo, KhoaRepository khoaRepo, LichLamViecRepository lichRepo)
        {
            this.phongRepo = phongRepo;
            this.khoaRepo = khoaRepo;
            this.lichRepo = lichRepo;
        }

        public List<PhongKham> LayDanhSachPhong()
        {
            return phongRepo.GetAll();
        }

        public PhongKham? TimPhong(string ma)
        {
            return phongRepo.GetById(ma);
        }

        public void ThemPhong(PhongKham phong)
        {
            if (string.IsNullOrWhiteSpace(phong.MaPhong) || string.IsNullOrWhiteSpace(phong.TenPhong))
                throw new Exception("Ma phong va ten phong khong duoc de trong!");

            if (phongRepo.GetById(phong.MaPhong) != null)
                throw new Exception("Ma phong da ton tai!");

            if (khoaRepo.GetById(phong.MaKhoa) == null)
                throw new Exception("Ma khoa khong ton tai!");

            phongRepo.Add(phong);
        }

        public void CapNhatPhong(PhongKham phongMoi)
        {
            if (phongRepo.GetById(phongMoi.MaPhong) == null)
                throw new Exception("Khong tim thay phong kham!");

            if (string.IsNullOrWhiteSpace(phongMoi.TenPhong))
                throw new Exception("Ten phong khong duoc de trong!");

            if (khoaRepo.GetById(phongMoi.MaKhoa) == null)
                throw new Exception("Ma khoa khong ton tai!");

            phongRepo.Update(phongMoi);
        }

        public void XoaPhong(string ma)
        {
            if (phongRepo.GetById(ma) == null)
                throw new Exception("Khong tim thay phong kham!");

            foreach (LichLamViec l in lichRepo.GetAll())
            {
                if (l.MaPhong == ma)
                    throw new Exception("Khong the xoa vi phong dang co lich lam viec!");
            }

            phongRepo.Delete(ma);
        }
    }
}