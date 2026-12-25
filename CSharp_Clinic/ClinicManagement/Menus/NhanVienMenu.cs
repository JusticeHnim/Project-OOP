using System;
using System.Collections.Generic;
using ClinicManagement.Models;
using ClinicManagement.Services;
using ClinicManagement.Utils;

namespace ClinicManagement.Menus
{
    public class NhanVienMenu
    {
        private readonly NhanVienService nvService;

        public NhanVienMenu(NhanVienService nvService)
        {
            this.nvService = nvService;
        }

        public void HienThi()
        {
            while (true)
            {
                Console.WriteLine("\n===== QUAN LY NHAN VIEN =====");
                Console.WriteLine("1. Them nhan vien");
                Console.WriteLine("2. Hien thi danh sach nhan vien");
                Console.WriteLine("3. Tim nhan vien theo ma");
                Console.WriteLine("4. Cap nhat nhan vien");
                Console.WriteLine("5. Xoa nhan vien");
                Console.WriteLine("6. Sap xep nhan vien");
                Console.WriteLine("7. Tinh tong luong");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon chuc nang: ");
                string chon = (Console.ReadLine() ?? "").Trim();

                try
                {
                    switch (chon)
                    {
                        case "1": Them(); break;
                        case "2": InDanhSach(nvService.LayDanhSachNhanVien()); break;
                        case "3": Tim(); break;
                        case "4": CapNhat(); break;
                        case "5": Xoa(); break;
                        case "6": SapXep(); break;
                        case "7": TinhTongLuong(); break;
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
            Console.WriteLine("\n--- THEM NHAN VIEN ---");
            Console.WriteLine("Chon loai: 1. Bac si  |  2. Y ta  |  3. Nhan vien tiep nhan");
            Console.Write("Chon (1-3): ");
            string loai = (Console.ReadLine() ?? "").Trim();
            if (loai != "1" && loai != "2" && loai != "3")
            {
                Console.WriteLine("Loai nhan vien khong hop le!");
                return;
            }

            string ma = InputHelper.NhapChuoi("Ma nhan vien (vd NV001): ");
            string hoTen = InputHelper.NhapChuoi("Ho ten: ");
            DateTime ngaySinh = InputHelper.NhapNgay("Ngay sinh");
            Nguoi.Sex gioiTinh = InputHelper.NhapGioiTinh();
            string sdt = InputHelper.NhapChuoi("So dien thoai: ");
            string diaChi = InputHelper.NhapChuoi("Dia chi: ");
            DateTime ngayVaoLam = InputHelper.NhapNgay("Ngay vao lam");
            decimal luongCoBan = InputHelper.NhapDecimalKhongAm("Luong co ban: ");
            string maKhoa = InputHelper.NhapChuoi("Ma khoa: ");
            string trangThai = InputHelper.NhapChuoi("Trang thai (vd DangLam): ");

            NhanVien nv;
            if (loai == "1")
            {
                string chuyenMon = InputHelper.NhapChuoi("Chuyen mon: ");
                string chungChi = InputHelper.NhapChuoi("So chung chi hanh nghe: ");
                string hocVi = InputHelper.NhapChuoi("Hoc vi: ");
                nv = new BacSi(ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                               ngayVaoLam, luongCoBan, maKhoa, trangThai,
                               chuyenMon, chungChi, hocVi);
            }
            else if (loai == "2")
            {
                string trinhDo = InputHelper.NhapChuoi("Trinh do: ");
                string chungChi = InputHelper.NhapChuoi("Chung chi: ");
                nv = new YTa(ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                             ngayVaoLam, luongCoBan, maKhoa, trangThai,
                             trinhDo, chungChi);
            }
            else
            {
                string quay = InputHelper.NhapChuoi("Quay tiep nhan: ");
                string ca = InputHelper.NhapChuoi("Ca lam viec: ");
                nv = new NhanVienTiepNhan(ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                                          ngayVaoLam, luongCoBan, maKhoa, trangThai,
                                          quay, ca);
            }

            nvService.ThemNhanVien(nv);
            Console.WriteLine("Them nhan vien thanh cong!");
        }

        private void InDanhSach(List<NhanVien> ds)
        {
            Console.WriteLine("\n--- DANH SACH NHAN VIEN ---");
            if (ds.Count == 0)
            {
                Console.WriteLine("Chua co nhan vien nao.");
                return;
            }

            foreach (NhanVien nv in ds)
            {
                Console.WriteLine(nv.ToString());
                Console.WriteLine("Luong thuc lanh: " + nv.TinhLuong().ToString("N0"));
                Console.WriteLine("------------------------");
            }
        }

        private void Tim()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma nhan vien can tim: ");
            NhanVien? nv = nvService.TimNhanVien(ma);
            if (nv == null)
            {
                Console.WriteLine("Khong tim thay nhan vien: " + ma);
            }
            else
            {
                Console.WriteLine("\n" + nv.ToString());
                Console.WriteLine("Luong thuc lanh: " + nv.TinhLuong().ToString("N0"));
            }
        }

        private void CapNhat()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma nhan vien can cap nhat: ");
            NhanVien? cu = nvService.TimNhanVien(ma);
            if (cu == null)
            {
                Console.WriteLine("Khong tim thay nhan vien: " + ma);
                return;
            }

            Console.WriteLine("Thong tin cu:\n" + cu.ToString());
            string hoTen = InputHelper.NhapChuoi("Ho ten moi: ");
            DateTime ngaySinh = InputHelper.NhapNgay("Ngay sinh moi");
            Nguoi.Sex gioiTinh = InputHelper.NhapGioiTinh();
            string sdt = InputHelper.NhapChuoi("So dien thoai moi: ");
            string diaChi = InputHelper.NhapChuoi("Dia chi moi: ");
            decimal luongCoBan = InputHelper.NhapDecimalKhongAm("Luong co ban moi: ");
            string maKhoa = InputHelper.NhapChuoi("Ma khoa moi: ");
            string trangThai = InputHelper.NhapChuoi("Trang thai moi: ");

            NhanVien moi;
            if (cu is BacSi)
            {
                string chuyenMon = InputHelper.NhapChuoi("Chuyen mon moi: ");
                string chungChi = InputHelper.NhapChuoi("So chung chi hanh nghe moi: ");
                string hocVi = InputHelper.NhapChuoi("Hoc vi moi: ");
                moi = new BacSi(cu.MaNguoi, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                                cu.NgayVaoLam, luongCoBan, maKhoa, trangThai,
                                chuyenMon, chungChi, hocVi);
            }
            else if (cu is YTa)
            {
                string trinhDo = InputHelper.NhapChuoi("Trinh do moi: ");
                string chungChi = InputHelper.NhapChuoi("Chung chi moi: ");
                moi = new YTa(cu.MaNguoi, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                              cu.NgayVaoLam, luongCoBan, maKhoa, trangThai,
                              trinhDo, chungChi);
            }
            else
            {
                string quay = InputHelper.NhapChuoi("Quay tiep nhan moi: ");
                string ca = InputHelper.NhapChuoi("Ca lam viec moi: ");
                moi = new NhanVienTiepNhan(cu.MaNguoi, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                                           cu.NgayVaoLam, luongCoBan, maKhoa, trangThai,
                                           quay, ca);
            }

            nvService.CapNhatNhanVien(moi);
            Console.WriteLine("Cap nhat nhan vien thanh cong!");
        }

        private void Xoa()
        {
            string ma = InputHelper.NhapChuoi("Nhap ma nhan vien can xoa: ");
            nvService.XoaNhanVien(ma);
            Console.WriteLine("Xoa nhan vien thanh cong!");
        }

        private void SapXep()
        {
            Console.WriteLine("1. Sap xep theo ten (A -> Z)");
            Console.WriteLine("2. Sap xep theo luong thuc lanh (cao -> thap)");
            Console.Write("Chon (1-2): ");
            string c = (Console.ReadLine() ?? "").Trim();
            if (c == "1")
                InDanhSach(nvService.SapXepNhanVien(false));
            else if (c == "2")
                InDanhSach(nvService.SapXepNhanVien(true));
            else
                Console.WriteLine("Lua chon khong hop le!");
        }

        private void TinhTongLuong()
        {
            decimal tong = nvService.TinhTongLuong();
            Console.WriteLine("Tong luong toan bo nhan vien: " + tong.ToString("N0"));
        }
    }
}