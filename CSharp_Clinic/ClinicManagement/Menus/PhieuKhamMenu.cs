using System;
using System.Globalization;
using ClinicManagement.Models;
using ClinicManagement.Services;

namespace ClinicManagement.Menus
{
    public class PhieuKhamMenu
    {
        private readonly PhieuKhamService phieuKhamService;
        private readonly ChanDoanService chanDoanService;

        public PhieuKhamMenu(PhieuKhamService phieuKhamService, ChanDoanService chanDoanService)
        {
            this.phieuKhamService = phieuKhamService;
            this.chanDoanService = chanDoanService;
        }

        public void HienThiMenu()
        {
            while (true)
            {
                Console.WriteLine("\nQUAN LY PHIEU KHAM VA CHAN DOAN");
                Console.WriteLine("1. Xem danh sach phieu kham");
                Console.WriteLine("2. Tao phieu kham");
                Console.WriteLine("3. Tim phieu kham theo ma");
                Console.WriteLine("4. Tim phieu kham theo ma benh nhan");
                Console.WriteLine("5. Cap nhat phieu kham");
                Console.WriteLine("6. Huy phieu kham");
                Console.WriteLine("7. Them chan doan");
                Console.WriteLine("8. Cap nhat chan doan");
                Console.WriteLine("9. Tim chan doan theo ma phieu");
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
                        XemDanhSachPhieuKham();
                        break;
                    case "2":
                        TaoPhieuKham();
                        break;
                    case "3":
                        TimPhieuKham();
                        break;
                    case "4":
                        TimPhieuTheoBenhNhan();
                        break;
                    case "5":
                        CapNhatPhieuKham();
                        break;
                    case "6":
                        HuyPhieuKham();
                        break;
                    case "7":
                        ThemChanDoan();
                        break;
                    case "8":
                        CapNhatChanDoan();
                        break;
                    case "9":
                        TimChanDoanTheoPhieu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            }
        }

        private void XemDanhSachPhieuKham()
        {
            try
            {
                var danhSach = phieuKhamService.LayDanhSachPhieuKham();
                if (danhSach.Count == 0)
                {
                    Console.WriteLine("Danh sach phieu kham trong.");
                    return;
                }

                foreach (PhieuKham phieuKham in danhSach)
                {
                    Console.WriteLine(phieuKham.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi lay danh sach phieu kham: {ex.Message}");
            }
        }

        private void TaoPhieuKham()
        {
            ThongTinPhieuKham thongTin = NhapThongTinPhieuKham();
            var phieuKham = new PhieuKham(
                thongTin.MaPhieu,
                thongTin.MaBenhNhan,
                thongTin.MaBacSi,
                thongTin.MaKhoa,
                thongTin.MaPhong,
                thongTin.NgayKham,
                thongTin.LyDoKham,
                "ChoKham");

            try
            {
                phieuKhamService.TaoPhieuKham(phieuKham);
                Console.WriteLine("Tao phieu kham thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tao phieu kham: {ex.Message}");
            }
        }

        private void TimPhieuKham()
        {
            string ma = DocString("Nhap ma phieu kham: ");

            try
            {
                PhieuKham phieuKham = phieuKhamService.TimPhieuKham(ma);
                Console.WriteLine(phieuKham.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tim phieu kham: {ex.Message}");
            }
        }

        private void TimPhieuTheoBenhNhan()
        {
            string maBenhNhan = DocString("Nhap ma benh nhan: ");

            try
            {
                var danhSach = phieuKhamService.TimPhieuTheoBenhNhan(maBenhNhan);
                if (danhSach.Count == 0)
                {
                    Console.WriteLine("Benh nhan chua co phieu kham.");
                    return;
                }

                foreach (PhieuKham phieuKham in danhSach)
                {
                    Console.WriteLine(phieuKham.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tim phieu theo benh nhan: {ex.Message}");
            }
        }

        private void CapNhatPhieuKham()
        {
            string ma = DocString("Nhap ma phieu kham can cap nhat: ");
            PhieuKham phieuHienTai;

            try
            {
                phieuHienTai = phieuKhamService.TimPhieuKham(ma);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tim phieu kham: {ex.Message}");
                return;
            }

            Console.WriteLine("Nhap thong tin phieu kham moi:");
            ThongTinPhieuKham thongTin = NhapThongTinPhieuKham(ma);
            var phieuKham = new PhieuKham(
                thongTin.MaPhieu,
                thongTin.MaBenhNhan,
                thongTin.MaBacSi,
                thongTin.MaKhoa,
                thongTin.MaPhong,
                thongTin.NgayKham,
                thongTin.LyDoKham,
                phieuHienTai.TrangThai);

            try
            {
                phieuKhamService.CapNhatPhieuKham(phieuKham);
                Console.WriteLine("Cap nhat phieu kham thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi cap nhat phieu kham: {ex.Message}");
            }
        }

        private void HuyPhieuKham()
        {
            string ma = DocString("Nhap ma phieu kham can huy: ");

            try
            {
                phieuKhamService.HuyPhieuKham(ma);
                Console.WriteLine("Huy phieu kham thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi huy phieu kham: {ex.Message}");
            }
        }

        private void ThemChanDoan()
        {
            Console.WriteLine("Nhap thong tin chan doan:");
            ChanDoan chanDoan = NhapThongTinChanDoan();

            try
            {
                chanDoanService.ThemChanDoan(chanDoan);
                Console.WriteLine("Them chan doan thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi them chan doan: {ex.Message}");
            }
        }

        private void CapNhatChanDoan()
        {
            Console.WriteLine("Nhap ma chan doan va ma phieu can cap nhat:");
            ChanDoan chanDoan = NhapThongTinChanDoan();

            try
            {
                chanDoanService.CapNhatChanDoan(chanDoan);
                Console.WriteLine("Cap nhat chan doan thanh cong.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi cap nhat chan doan: {ex.Message}");
            }
        }

        private void TimChanDoanTheoPhieu()
        {
            string maPhieu = DocString("Nhap ma phieu kham: ");

            try
            {
                var danhSach = chanDoanService.TimChanDoanTheoPhieu(maPhieu);
                if (danhSach.Count == 0)
                {
                    Console.WriteLine("Khong tim thay chan doan cho phieu kham nay.");
                    return;
                }

                foreach (ChanDoan chanDoan in danhSach)
                {
                    Console.WriteLine(chanDoan.HienThiChanDoan());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi tim chan doan: {ex.Message}");
            }
        }

        private ThongTinPhieuKham NhapThongTinPhieuKham(string? maPhieuMacDinh = null)
        {
            string maPhieu = maPhieuMacDinh ?? DocString("Ma phieu: ");
            return new ThongTinPhieuKham
            {
                MaPhieu = maPhieu,
                MaBenhNhan = DocString("Ma benh nhan: "),
                MaBacSi = DocString("Ma bac si: "),
                MaKhoa = DocString("Ma khoa: "),
                MaPhong = DocString("Ma phong: "),
                NgayKham = DocNgay("Ngay kham (yyyy-MM-dd): "),
                LyDoKham = DocString("Ly do kham: ")
            };
        }

        private ChanDoan NhapThongTinChanDoan()
        {
            return new ChanDoan(
                DocString("Ma chan doan: "),
                DocString("Ma phieu: "),
                DocString("Trieu chung: "),
                DocString("Ket qua kham: "),
                DocString("Ten benh: "),
                DocString("Ghi chu: "));
        }

        private string DocString(string loiNhac)
        {
            Console.Write(loiNhac);
            return Console.ReadLine() ?? string.Empty;
        }

        private DateTime DocNgay(string loiNhac)
        {
            while (true)
            {
                string ngay = DocString(loiNhac);
                if (DateTime.TryParseExact(
                    ngay,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime ketQua))
                {
                    return ketQua;
                }

                Console.WriteLine("Ngay khong hop le. Vui long nhap theo yyyy-MM-dd.");
            }
        }

        private sealed class ThongTinPhieuKham
        {
            public string MaPhieu { get; set; } = string.Empty;
            public string MaBenhNhan { get; set; } = string.Empty;
            public string MaBacSi { get; set; } = string.Empty;
            public string MaKhoa { get; set; } = string.Empty;
            public string MaPhong { get; set; } = string.Empty;
            public DateTime NgayKham { get; set; }
            public string LyDoKham { get; set; } = string.Empty;
        }
    }
}
