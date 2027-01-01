using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Repositories;

namespace ClinicManagement.Services
{
    public class LichLamViecService
    {
        private LichLamViecRepository lichRepo;
        private NhanVienRepository nvRepo;
        private PhongKhamRepository phongRepo;

        public LichLamViecService(LichLamViecRepository lichRepo, NhanVienRepository nvRepo, PhongKhamRepository phongRepo)
        {
            this.lichRepo = lichRepo;
            this.nvRepo = nvRepo;
            this.phongRepo = phongRepo;
        }

        public List<LichLamViec> LayDanhSachLich()
        {
            return lichRepo.GetAll();
        }

        public LichLamViec? TimLich(string ma)
        {
            return lichRepo.GetById(ma);
        }

        public bool KiemTraTrungLich(LichLamViec lichMoi)
        {
            foreach (LichLamViec lichCu in lichRepo.GetAll())
            {
                // Khi cap nhat thi bo qua chinh no.
                if (lichCu.MaLich == lichMoi.MaLich)
                    continue;

                if (lichMoi.KiemTraTrungLich(lichCu))
                    return true;
            }
            return false;
        }

        public void ThemLich(LichLamViec lich)
        {
            if (string.IsNullOrWhiteSpace(lich.MaLich))
                throw new Exception("Ma lich khong duoc de trong!");

            if (lichRepo.GetById(lich.MaLich) != null)
                throw new Exception("Ma lich da ton tai!");

            if (!lich.KiemTraHopLe())
                throw new Exception("Thong tin lich khong hop le (kiem tra ma NV, ma phong, gio ket thuc > gio bat dau)!");

            if (nvRepo.GetById(lich.MaNhanVien) == null)
                throw new Exception("Nhan vien khong ton tai!");

            if (phongRepo.GetById(lich.MaPhong) == null)
                throw new Exception("Phong kham khong ton tai!");

            if (KiemTraTrungLich(lich))
                throw new Exception("Lich bi trung gio voi nhan vien hoac phong kham khac!");

            lichRepo.Add(lich);
        }

        public void CapNhatLich(LichLamViec lichMoi)
        {
            if (lichRepo.GetById(lichMoi.MaLich) == null)
                throw new Exception("Khong tim thay lich lam viec!");

            if (!lichMoi.KiemTraHopLe())
                throw new Exception("Thong tin lich khong hop le!");

            if (nvRepo.GetById(lichMoi.MaNhanVien) == null)
                throw new Exception("Nhan vien khong ton tai!");

            if (phongRepo.GetById(lichMoi.MaPhong) == null)
                throw new Exception("Phong kham khong ton tai!");

            if (KiemTraTrungLich(lichMoi))
                throw new Exception("Lich bi trung gio voi nhan vien hoac phong kham khac!");

            lichRepo.Update(lichMoi);
        }

        public void XoaLich(string ma)
        {
            if (lichRepo.GetById(ma) == null)
                throw new Exception("Khong tim thay lich lam viec!");

            lichRepo.Delete(ma);
        }

        public List<LichLamViec> TimLichTheoNhanVien(string maNV)
        {
            List<LichLamViec> kq = new List<LichLamViec>();
            foreach (LichLamViec l in lichRepo.GetAll())
            {
                if (l.MaNhanVien == maNV)
                    kq.Add(l);
            }
            return kq;
        }

        public List<LichLamViec> TimLichTheoNgay(DateTime ngay)
        {
            List<LichLamViec> kq = new List<LichLamViec>();
            foreach (LichLamViec l in lichRepo.GetAll())
            {
                if (l.NgayLam.Date == ngay.Date)
                    kq.Add(l);
            }
            return kq;
        }
    }
}