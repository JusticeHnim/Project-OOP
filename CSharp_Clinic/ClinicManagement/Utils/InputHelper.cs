using System;
using System.Globalization;
using ClinicManagement.Models;

namespace ClinicManagement.Utils
{
    public static class InputHelper
    {
        public static string NhapChuoi(string nhan)
        {
            while (true)
            {
                Console.Write(nhan);
                string s = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Trim();
                Console.WriteLine("Khong duoc de trong, vui long nhap lai!");
            }
        }

        // Cho phep de trong (vd: mo ta).
        public static string NhapChuoiTuyChon(string nhan)
        {
            Console.Write(nhan);
            string s = Console.ReadLine() ?? "";
            return s.Trim();
        }

        public static decimal NhapDecimalKhongAm(string nhan)
        {
            while (true)
            {
                Console.Write(nhan);
                string s = Console.ReadLine() ?? "";
                decimal giaTri;
                bool ok = decimal.TryParse(
                    s.Trim(),
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out giaTri
                );
                if (ok && giaTri >= 0)
                    return giaTri;
                Console.WriteLine("Vui long nhap so khong am (vd: 15000000)!");
            }
        }

        public static DateTime NhapNgay(string nhan)
        {
            while (true)
            {
                Console.Write(nhan + " (yyyy-MM-dd): ");
                string s = Console.ReadLine() ?? "";
                DateTime ngay;
                bool ok = DateTime.TryParseExact(
                    s.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out ngay
                );
                if (ok)
                    return ngay;
                Console.WriteLine("Sai dinh dang ngay! Vi du dung: 2026-12-26");
            }
        }

        public static TimeSpan NhapGio(string nhan)
        {
            while (true)
            {
                Console.Write(nhan + " (HH:mm:ss): ");
                string s = Console.ReadLine() ?? "";
                TimeSpan gio;
                bool ok = TimeSpan.TryParseExact(
                    s.Trim(),
                    @"hh\:mm\:ss",
                    CultureInfo.InvariantCulture,
                    out gio
                );
                if (ok)
                    return gio;
                Console.WriteLine("Sai dinh dang gio! Vi du dung: 08:00:00");
            }
        }

        public static Nguoi.Sex NhapGioiTinh()
        {
            while (true)
            {
                Console.WriteLine("Chon gioi tinh: 1. Nam  |  2. Nu  |  3. Khac");
                Console.Write("Chon (1-3): ");
                string chon = (Console.ReadLine() ?? "").Trim();
                if (chon == "1") return Nguoi.Sex.Nam;
                if (chon == "2") return Nguoi.Sex.Nu;
                if (chon == "3") return Nguoi.Sex.Khac;
                Console.WriteLine("Chi duoc chon 1, 2 hoac 3!");
            }
        }

        public static void DungManHinh()
        {
            Console.WriteLine();
            Console.Write("Nhan phim Enter de tiep tuc...");
            Console.ReadLine();
        }
    }
}