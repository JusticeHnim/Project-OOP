using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.Utils;

namespace ClinicManagement.Menus
{
    public class KhoaMenu
    {
        private readonly KhoaService khoaService;

        public KhoaMenu(KhoaService khoaService)
        {
            this.khoaService = khoaService;
        }

        public void HienThi()
        {
            while (true)
            {
                Console.WriteLine("\n===== QUAN LY KHOA =====");
                Console.WriteLine("1. Them khoa");
                Console.WriteLine("2. Hien thi danh sach khoa");
                Console.WriteLine("3. Tim khoa theo ma");
                Console.WriteLine("4. Cap nhat khoa");
                Console.WriteLine("5. Xoa khoa");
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

        private void Them()
        {
            Console.WriteLine("\n--- THEM KHOA ---");
            string ma = InputHelper.NhapChuoi("Ma khoa (vd K001): ");
            string ten = InputHelper.NhapChuoi("Ten khoa: ");
            string moTa = InputHelper.NhapChuoiTuyChon("Mo ta: ");
            string sdt = InputHelper.NhapChuoi("So dien thoai: ");

            Khoa khoa = new Khoa(ma, ten, moTa, sdt);
            khoaService.ThemKhoa(khoa);
            Console.WriteLine("Them khoa thanh cong!");
        }

        private void HienThiDanhSach()
        {
            Console.WriteLine("\n--- DANH SACH KHOA ---");
            List<Khoa> ds = khoaService.LayDanhSachKhoa();
            if (ds.Count == 0)
            {
                Console.WriteLine("Chua co khoa nao.");
                return;
            }

            foreach (Khoa k in ds)
            {
                Console.WriteLine(k.ToString());
                Console.WriteLine("------------------------");
            }
        }

        private void Tim()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma khoa can tim: ");
            Khoa? k = khoaService.TimKhoa(ma);
            if (k == null)
                Console.WriteLine("Khong tim thay khoa: " + ma);
            else
                Console.WriteLine("\n" + k.ToString());
        }

        private void CapNhat()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma khoa can cap nhat: ");
            Khoa? cu = khoaService.TimKhoa(ma);
            if (cu == null)
            {
                Console.WriteLine("Khong tim thay khoa: " + ma);
                return;
            }

            Console.WriteLine("Thong tin cu:\n" + cu.ToString());
            string ten = InputHelper.NhapChuoi("Ten khoa moi: ");
            string moTa = InputHelper.NhapChuoiTuyChon("Mo ta moi: ");
            string sdt = InputHelper.NhapChuoi("So dien thoai moi: ");

            Khoa moi = new Khoa(cu.MaKhoa, ten, moTa, sdt);
            khoaService.CapNhatKhoa(moi);
            Console.WriteLine("Cap nhat khoa thanh cong!");
        }

        private void Xoa()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma khoa can xoa: ");
            khoaService.XoaKhoa(ma);
            Console.WriteLine("Xoa khoa thanh cong!");
        }
    }
}