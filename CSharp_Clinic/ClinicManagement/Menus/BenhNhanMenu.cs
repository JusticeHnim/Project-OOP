using System;
using System.Globalization;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Menus
{
    public class BenhNhanMenu
    {
        private readonly BenhNhanService benhNhanService;

        public BenhNhanMenu(BenhNhanService benhNhanService)
        {
            this.benhNhanService = benhNhanService;
        }

        public void HienThiMenu()
        {
            while (true)
            {
                Console.WriteLine("\nQUAN LY BENH NHAN");
                Console.WriteLine("1. Xem danh sach benh nhan");
                Console.WriteLine("2. Tim benh nhan theo ma");
                Console.WriteLine("3. Dang ky benh nhan moi");
                Console.WriteLine("4. Cap nhat thong tin benh nhan");
                Console.WriteLine("5. Xoa benh nhan");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon chuc nang: ");

                string? choice = Console.ReadLine();
                if (choice == null)
                {
                    return;
                }

                switch (choice.Trim())
                {
                    case "1":
                        XemDanhSachBenhNhan();
                        break;
                    case "2":
                        TimBenhNhan();
                        break;
                    case "3":
                        DangKyBenhNhan();
                        break;
                    case "4":
                        CapNhatBenhNhan();
                        break;
                    case "5":
                        XoaBenhNhan();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            }
        }

        private void XemDanhSachBenhNhan()
        {
            try
            {
                var danhSach = benhNhanService.LayDanhSachBenhNhan();
                if (danhSach.Count == 0)
                {
                    Console.WriteLine("Danh sach benh nhan trong.");
                    return;
                }

                foreach (BenhNhan benhNhan in danhSach)
                {
                    Console.WriteLine(benhNhan.HienThiThongTin());
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi lay danh sach benh nhan: {ex.Message}");
            }
        }

        private void TimBenhNhan()
        {
            string ma = DocString("Nhap ma benh nhan: ");

            try
            {
                BenhNhan benhNhan = benhNhanService.TimBenhNhan(ma);
                Console.WriteLine(benhNhan.HienThiThongTin());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tim benh nhan: {ex.Message}");
            }
        }

        private void DangKyBenhNhan()
        {
            Console.WriteLine("Nhap thong tin benh nhan:");
            string maNguoi = DocString("Ma benh nhan: ");
            ThongTinChung thongTin = NhapThongTinChung();
            string maBaoHiemYTe = DocString("Ma bao hiem y te: ");
            string tienSuBenh = DocString("Tien su benh: ");
            string diUng = DocString("Di ung: ");

            var benhNhan = new BenhNhan(
                maNguoi,
                thongTin.HoTen,
                thongTin.NgaySinh,
                thongTin.GioiTinh,
                thongTin.SoDienThoai,
                thongTin.DiaChi,
                maBaoHiemYTe,
                tienSuBenh,
                diUng,
                DateTime.Today);

            try
            {
                benhNhanService.DangKyBenhNhan(benhNhan);
                Console.WriteLine("Dang ky benh nhan thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi dang ky benh nhan: {ex.Message}");
            }
        }

        private void CapNhatBenhNhan()
        {
            string ma = DocString("Nhap ma benh nhan can cap nhat: ");
            Console.WriteLine("Nhap thong tin cap nhat:");
            ThongTinChung thongTin = NhapThongTinChung();
            string maBaoHiemYTe = DocString("Ma bao hiem y te: ");
            string tienSuBenh = DocString("Tien su benh: ");
            string diUng = DocString("Di ung: ");

            try
            {
                benhNhanService.CapNhatBenhNhan(
                    ma,
                    thongTin.HoTen,
                    thongTin.NgaySinh,
                    thongTin.GioiTinh,
                    thongTin.SoDienThoai,
                    thongTin.DiaChi,
                    maBaoHiemYTe,
                    tienSuBenh,
                    diUng);
                Console.WriteLine("Cap nhat benh nhan thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi cap nhat benh nhan: {ex.Message}");
            }
        }

        private void XoaBenhNhan()
        {
            string ma = DocString("Nhap ma benh nhan can xoa: ");

            try
            {
                benhNhanService.XoaBenhNhan(ma);
                Console.WriteLine("Xoa benh nhan thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi xoa benh nhan: {ex.Message}");
            }
        }

        private ThongTinChung NhapThongTinChung()
        {
            return new ThongTinChung
            {
                HoTen = DocString("Ho ten: "),
                NgaySinh = DocNgaySinh(),
                GioiTinh = ChonGioiTinh(),
                SoDienThoai = DocString("So dien thoai: "),
                DiaChi = DocString("Dia chi: ")
            };
        }

        private string DocString(string loiNhac)
        {
            Console.Write(loiNhac);
            return Console.ReadLine() ?? string.Empty;
        }

        private DateTime DocNgaySinh()
        {
            while (true)
            {
                string ngaySinh = DocString("Ngay sinh (yyyy-MM-dd): ");
                if (DateTime.TryParseExact(
                    ngaySinh,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime ketQua))
                {
                    return ketQua;
                }

                Console.WriteLine("Ngay sinh khong hop le. Vui long nhap theo yyyy-MM-dd.");
            }
        }

        private Nguoi.Sex ChonGioiTinh()
        {
            while (true)
            {
                Console.WriteLine("Gioi tinh: 1. Nam  2. Nu  3. Khac");
                string luaChon = DocString("Chon gioi tinh: ").Trim();

                switch (luaChon)
                {
                    case "1":
                    case "Nam":
                        return Nguoi.Sex.Nam;
                    case "2":
                    case "Nu":
                        return Nguoi.Sex.Nu;
                    case "3":
                    case "Khac":
                        return Nguoi.Sex.Khac;
                    default:
                        Console.WriteLine("Lua chon gioi tinh khong hop le.");
                        break;
                }
            }
        }

        private sealed class ThongTinChung
        {
            public string HoTen { get; set; } = string.Empty;
            public DateTime NgaySinh { get; set; }
            public Nguoi.Sex GioiTinh { get; set; }
            public string SoDienThoai { get; set; } = string.Empty;
            public string DiaChi { get; set; } = string.Empty;
        }
    }
}
