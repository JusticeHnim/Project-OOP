using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.Utils;

namespace ClinicManagement.Menus
{
    public class PhongKhamMenu
    {
        private readonly PhongKhamService phongService;

        public PhongKhamMenu(PhongKhamService phongService)
        {
            this.phongService = phongService;
        }

        public void HienThi()
        {
            while (true)
            {
                Console.WriteLine("\n===== QUAN LY PHONG KHAM =====");
                Console.WriteLine("1. Them phong kham");
                Console.WriteLine("2. Hien thi danh sach phong");
                Console.WriteLine("3. Tim phong theo ma");
                Console.WriteLine("4. Cap nhat phong kham");
                Console.WriteLine("5. Xoa phong kham");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon chuc nang: ");
                string chon = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (chon)
                    {
                        case "1": Them(); break;
                        case "2": HienThiDanhSach(); break;
                        case "3": Tim(); break;
                        case "4": CapNhat(); break;
                        case "5": Xoa(); break;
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

        private string ChonTrangThai()
        {
            while (true)
            {
                Console.WriteLine("Chon trang thai: 1. Trong  |  2. Dang su dung  |  3. Bao tri");
                Console.Write("Chon (1-3): ");
                string c = (Console.ReadLine() ?? "").Trim();
                if (c == "1") return "Trong";
                if (c == "2") return "Dang su dung";
                if (c == "3") return "Bao tri";
                Console.WriteLine("Chi duoc chon 1, 2 hoac 3!");
            }
        }

        private void Them()
        {
            Console.WriteLine("\n--- THEM PHONG KHAM ---");
            string ma = InputHelper.NhapChuoi("Ma phong (vd P001): ");
            string ten = InputHelper.NhapChuoi("Ten phong: ");
            string loai = InputHelper.NhapChuoi("Loai phong: ");
            string maKhoa = InputHelper.NhapChuoi("Ma khoa: ");
            string trangThai = ChonTrangThai();

            PhongKham phong = new PhongKham(ma, ten, loai, maKhoa, trangThai);
            phongService.ThemPhong(phong);
            Console.WriteLine("Them phong kham thanh cong!");
        }

        private void HienThiDanhSach()
        {
            Console.WriteLine("\n--- DANH SACH PHONG KHAM ---");
            List<PhongKham> ds = phongService.LayDanhSachPhong();
            if (ds.Count == 0)
            {
                Console.WriteLine("Chua co phong kham nao.");
                return;
            }

            foreach (PhongKham p in ds)
            {
                Console.WriteLine(p.ToString());
                Console.WriteLine("------------------------");
            }
        }

        private void Tim()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma phong can tim: ");
            PhongKham? p = phongService.TimPhong(ma);
            if (p == null)
                Console.WriteLine("Khong tim thay phong: " + ma);
            else
                Console.WriteLine("\n" + p.ToString());
        }

        private void CapNhat()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma phong can cap nhat: ");
            PhongKham? cu = phongService.TimPhong(ma);
            if (cu == null)
            {
                Console.WriteLine("Khong tim thay phong: " + ma);
                return;
            }

            Console.WriteLine("Thong tin cu:\n" + cu.ToString());
            string ten = InputHelper.NhapChuoi("Ten phong moi: ");
            string loai = InputHelper.NhapChuoi("Loai phong moi: ");
            string maKhoa = InputHelper.NhapChuoi("Ma khoa moi: ");
            string trangThai = ChonTrangThai();

            PhongKham moi = new PhongKham(cu.MaPhong, ten, loai, maKhoa, trangThai);
            phongService.CapNhatPhong(moi);
            Console.WriteLine("Cap nhat phong kham thanh cong!");
        }

        private void Xoa()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma phong can xoa: ");
            phongService.XoaPhong(ma);
            Console.WriteLine("Xoa phong kham thanh cong!");
        }
    }
}