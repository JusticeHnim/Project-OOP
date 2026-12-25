using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Repositories;

namespace ClinicManagement.Services
{
    public class KhoaService
    {
        private KhoaRepository khoaRepo;
        private NhanVienRepository nhanVienRepo;
        private PhongKhamRepository phongRepo;

        public KhoaService(KhoaRepository khoaRepo, NhanVienRepository nhanVienRepo, PhongKhamRepository phongRepo)
        {
            this.khoaRepo = khoaRepo;
            this.nhanVienRepo = nhanVienRepo;
            this.phongRepo = phongRepo;
        }

        public List<Khoa> LayDanhSachKhoa()
        {
            return khoaRepo.GetAll();
        }

        public Khoa? TimKhoa(string ma)
        {
            return khoaRepo.GetById(ma);
        }

        public void ThemKhoa(Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.MaKhoa) || string.IsNullOrWhiteSpace(khoa.TenKhoa))
                throw new Exception("Ma khoa va ten khoa khong duoc de trong!");

            if (khoaRepo.GetById(khoa.MaKhoa) != null)
                throw new Exception("Ma khoa da ton tai!");

            khoaRepo.Add(khoa);
        }

        public void CapNhatKhoa(Khoa khoaMoi)
        {
            if (khoaRepo.GetById(khoaMoi.MaKhoa) == null)
                throw new Exception("Khong tim thay khoa!");

            if (string.IsNullOrWhiteSpace(khoaMoi.TenKhoa))
                throw new Exception("Ten khoa khong duoc de trong!");

            khoaRepo.Update(khoaMoi);
        }

        public void XoaKhoa(string ma)
        {
            if (khoaRepo.GetById(ma) == null)
                throw new Exception("Khong tim thay khoa!");

            foreach (NhanVien nv in nhanVienRepo.GetAll())
            {
                if (nv.MaKhoa == ma)
                    throw new Exception("Khong the xoa vi van con nhan vien thuoc khoa nay!");
            }

            foreach (PhongKham p in phongRepo.GetAll())
            {
                if (p.MaKhoa == ma)
                    throw new Exception("Khong the xoa vi van con phong kham thuoc khoa nay!");
            }

            khoaRepo.Delete(ma);
        }
    }
}