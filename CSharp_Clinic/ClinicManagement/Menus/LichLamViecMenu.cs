using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.Utils;

namespace ClinicManagement.Menus
{
    public class LichLamViecMenu
    {
        private readonly LichLamViecService lichService;

        public LichLamViecMenu(LichLamViecService lichService)
        {
            this.lichService = lichService;
        }

        public void HienThi()
        {
            while (true)
            {
                Console.WriteLine("\n===== QUAN LY LICH LAM VIEC =====");
                Console.WriteLine("1. Them lich lam viec");
                Console.WriteLine("2. Hien thi tat ca lich");
                Console.WriteLine("3. Tim lich theo ma lich");
                Console.WriteLine("4. Tim lich theo nhan vien");
                Console.WriteLine("5. Tim lich theo ngay");
                Console.WriteLine("6. Cap nhat lich lam viec");
                Console.WriteLine("7. Xoa lich lam viec");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon chuc nang: ");
                string chon = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (chon)
                    {
                        case "1": Them(); break;
                        case "2": InDanhSach(lichService.LayDanhSachLich()); break;
                        case "3": TimTheoMa(); break;
                        case "4": TimTheoNhanVien(); break;
                        case "5": TimTheoNgay(); break;
                        case "6": CapNhat(); break;
                        case "7": Xoa(); break;
                        case "0": return;
                        default:
                            Console.WriteLine("Lua chon khong hop le!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LOI: " + ex.Message);
                }

                InputHelper.DungManHinh();
            }
        }

        private void Them()
        {
            Console.WriteLine("\n--- THEM LICH LAM VIEC ---");
            string maLich = InputHelper.NhapChuoi("Ma lich (vd L001): ");
            string maNV = InputHelper.NhapChuoi("Ma nhan vien: ");
            string maPhong = InputHelper.NhapChuoi("Ma phong: ");
            DateTime ngayLam = InputHelper.NhapNgay("Ngay lam");
            TimeSpan gioBatDau = InputHelper.NhapGio("Gio bat dau");
            TimeSpan gioKetThuc = InputHelper.NhapGio("Gio ket thuc");
            string caLam = InputHelper.NhapChuoi("Ca lam (vd Sang/Chieu/Toi): ");
            string trangThai = InputHelper.NhapChuoi("Trang thai (vd DaPhanCong): ");

            LichLamViec lich = new LichLamViec(maLich, maNV, maPhong, ngayLam, gioBatDau, gioKetThuc, caLam, trangThai);
            lichService.ThemLich(lich);
            Console.WriteLine("Them lich lam viec thanh cong!");
        }

        private void InDanhSach(List<LichLamViec> ds)
        {
            Console.WriteLine("\n--- DANH SACH LICH LAM VIEC ---");
            if (ds.Count == 0)
            {
                Console.WriteLine("Khong co lich lam viec nao.");
                return;
            }

            foreach (LichLamViec l in ds)
            {
                Console.WriteLine(l.ToString());
                Console.WriteLine("------------------------");
            }
        }

        private void TimTheoMa()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma lich can tim: ");
            LichLamViec? l = lichService.TimLich(ma);
            if (l == null)
                Console.WriteLine("Khong tim thay lich: " + ma);
            else
                Console.WriteLine("\n" + l.ToString());
        }

        private void TimTheoNhanVien()
        {
            string maNV = InputHelper.NhapChuoi("Nhap ma nhan vien: ");
            InDanhSach(lichService.TimLichTheoNhanVien(maNV));
        }

        private void TimTheoNgay()
        {
            DateTime ngay = InputHelper.NhapNgay("Nhap ngay can xem");
            InDanhSach(lichService.TimLichTheoNgay(ngay));
        }

        private void CapNhat()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma lich can cap nhat: ");
            LichLamViec? cu = lichService.TimLich(ma);
            if (cu == null)
            {
                Console.WriteLine("Khong tim thay lich: " + ma);
                return;
            }

            Console.WriteLine("Thong tin cu:\n" + cu.ToString());
            string maNV = InputHelper.NhapChuoi("Ma nhan vien moi: ");
            string maPhong = InputHelper.NhapChuoi("Ma phong moi: ");
            DateTime ngayLam = InputHelper.NhapNgay("Ngay lam moi");
            TimeSpan gioBatDau = InputHelper.NhapGio("Gio bat dau moi");
            TimeSpan gioKetThuc = InputHelper.NhapGio("Gio ket thuc moi");
            string caLam = InputHelper.NhapChuoi("Ca lam moi: ");
            string trangThai = InputHelper.NhapChuoi("Trang thai moi: ");

            LichLamViec moi = new LichLamViec(cu.MaLich, maNV, maPhong, ngayLam, gioBatDau, gioKetThuc, caLam, trangThai);
            lichService.CapNhatLich(moi);
            Console.WriteLine("Cap nhat lich lam viec thanh cong!");
        }

        private void Xoa()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma lich can xoa: ");
            lichService.XoaLich(ma);
            Console.WriteLine("Xoa lich lam viec thanh cong!");
        }
    }
}