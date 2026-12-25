using System;
using System.Globalization;
using ClinicManagement.Models;

namespace ClinicManagement.Utils
{
    public static class CsvConvert
    {
        public static DateTime ToDate(string s)
        {
            return DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static string FromDate(DateTime d)
        {
            return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static TimeSpan ToTime(string s)
        {
            return TimeSpan.ParseExact(s, @"hh\:mm\:ss", CultureInfo.InvariantCulture);
        }

        public static string FromTime(TimeSpan t)
        {
            return t.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
        }

        // Chi nhan so thuan (vd 15000000 hoac 15000000.5), khong nhan dau phay hang nghin.
        public static decimal ToDecimal(string s)
        {
            return decimal.Parse(
                s,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture
            );
        }

        public static string FromDecimal(decimal d)
        {
            return d.ToString(CultureInfo.InvariantCulture);
        }

        public static Nguoi.Sex ToGioiTinh(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new Exception("Gioi tinh bi de trong.");

            switch (s.Trim().ToLower())
            {
                case "nam":
                    return Nguoi.Sex.Nam;
                case "nu":
                    return Nguoi.Sex.Nu;
                case "khac":
                    return Nguoi.Sex.Khac;
                default:
                    throw new Exception("Gioi tinh khong hop le: " + s);
            }
        }
    }
}