using System;
using System.Globalization;
using Sex = ClinicManagement.Models.Nguoi.Sex;

namespace ClinicManagement.Utils
{
    // Doi qua lai giua "chu trong CSV" va kieu du lieu cua C#.
    // Luon dung InvariantCulture de may nao cung doc/ghi cung mot kieu
    // (may tieng Viet coi dau , la dau thap phan, se lech voi Java).
    public static class CsvConvert
    {
        public static DateTime ToDate(string s)
            => DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static string FromDate(DateTime d)
            => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static TimeSpan ToTime(string s)
            => TimeSpan.ParseExact(s, @"hh\:mm\:ss", CultureInfo.InvariantCulture);

        public static string FromTime(TimeSpan t)
            => t.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);

        // Chi nhan so thap phan thuan (vd 15000000 hoac 15000000.5),
        // khong nhan dau phan cach hang nghin nhu 15,000,000.
        public static decimal ToDecimal(string s)
            => decimal.Parse(s,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture);

        public static string FromDecimal(decimal d)
            => d.ToString(CultureInfo.InvariantCulture);

        public static Sex ToGioiTinh(string s)
        {
            // Chan truong hop "5" (so) vi Enum.TryParse chap nhan so bat ky
            bool laSo = int.TryParse(s, out _);
            if (!laSo && Enum.TryParse(s, true, out Sex gt) && Enum.IsDefined(typeof(Sex), gt))
                return gt;
            throw new FormatException($"Gioi tinh khong hop le: '{s}'");
        }
    }
}
