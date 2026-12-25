using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Repositories;

namespace ClinicManagement.Services
{
    public class NhanVienService
    {
        private NhanVienRepository nvRepo;
        private KhoaRepository khoaRepo;
        private LichLamViecRepository lichRepo;

        public NhanVienService(NhanVienRepository nvRepo, KhoaRepository khoaRepo, LichLamViecRepository lichRepo)
        {
            this.nvRepo = nvRepo;
            this.khoaRepo = khoaRepo;
            this.lichRepo = lichRepo;
        }

        public List<NhanVien> LayDanhSachNhanVien()
        {
            return nvRepo.GetAll();
        }

        public NhanVien? TimNhanVien(string ma)
        {
            return nvRepo.GetById(ma);
        }

        public void ThemNhanVien(NhanVien nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNguoi) || string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Ma nhan vien va ho ten khong duoc de trong!");

            if (nvRepo.GetById(nv.MaNguoi) != null)
                throw new Exception("Ma nhan vien da ton tai!");

            if (khoaRepo.GetById(nv.MaKhoa) == null)
                throw new Exception("Ma khoa khong ton tai!");

            if (nv.LuongCoBan < 0)
                throw new Exception("Luong co ban khong duoc am!");

            if (nv.NgayVaoLam > DateTime.Today || nv.NgayVaoLam <= nv.NgaySinh)
                throw new Exception("Ngay vao lam khong hop le!");

            nvRepo.Add(nv);
        }

        public void CapNhatNhanVien(NhanVien nvMoi)
        {
            if (nvRepo.GetById(nvMoi.MaNguoi) == null)
                throw new Exception("Khong tim thay nhan vien!");

            if (string.IsNullOrWhiteSpace(nvMoi.HoTen))
                throw new Exception("Ho ten khong duoc de trong!");

            if (khoaRepo.GetById(nvMoi.MaKhoa) == null)
                throw new Exception("Ma khoa khong ton tai!");

            if (nvMoi.LuongCoBan < 0)
                throw new Exception("Luong co ban khong duoc am!");

            if (nvMoi.NgayVaoLam > DateTime.Today || nvMoi.NgayVaoLam <= nvMoi.NgaySinh)
                throw new Exception("Ngay vao lam khong hop le!");

            nvRepo.Update(nvMoi);
        }

        public void XoaNhanVien(string ma)
        {
            if (nvRepo.GetById(ma) == null)
                throw new Exception("Khong tim thay nhan vien!");

            foreach (LichLamViec l in lichRepo.GetAll())
            {
                if (l.MaNhanVien == ma)
                    throw new Exception("Khong the xoa vi nhan vien dang co lich lam viec!");
            }

            nvRepo.Delete(ma);
        }

        // theoLuong = false: sap xep theo ten A -> Z
        // theoLuong = true : sap xep theo luong thuc lanh cao -> thap
        public List<NhanVien> SapXepNhanVien(bool theoLuong = false)
        {
            List<NhanVien> ds = nvRepo.GetAll();

            for (int i = 0; i < ds.Count - 1; i++)
            {
                for (int j = i + 1; j < ds.Count; j++)
                {
                    bool canDoiCho = false;
                    if (theoLuong)
                    {
                        if (ds[i].TinhLuong() < ds[j].TinhLuong())
                            canDoiCho = true;
                    }
                    else
                    {
                        if (string.Compare(ds[i].HoTen, ds[j].HoTen, StringComparison.CurrentCultureIgnoreCase) > 0)
                            canDoiCho = true;
                    }

                    if (canDoiCho)
                    {
                        NhanVien temp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = temp;
                    }
                }
            }

            return ds;
        }

        public decimal TinhTongLuong()
        {
            decimal tong = 0;
            foreach (NhanVien nv in nvRepo.GetAll())
            {
                // Da hinh: BacSi, YTa, NhanVienTiepNhan tu tinh theo cong thuc rieng.
                tong += nv.TinhLuong();
            }
            return tong;
        }
    }
}