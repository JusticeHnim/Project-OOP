using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ClinicManagement.Utils
{
    public static class CsvHelper
    {
        // Bien ca doan text thanh danh sach dong, moi dong la danh sach o.
        // Di tung ky tu va nho "dang o trong ngoac kep hay khong"
        // nen o chua dau phay / nhay kep / xuong dong van doc dung.
        public static List<List<string>> ParseText(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        { field.Append('"'); i++; }      // "" nghia la mot dau "
                        else inQuotes = false;           // ket thuc ngoac kep
                    }
                    else field.Append(c);                // ke ca dau phay, xuong dong
                }
                else
                {
                    if (c == '"') inQuotes = true;
                    else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
                    else if (c == '\r') { }
                    else if (c == '\n')
                    {
                        row.Add(field.ToString()); field.Clear();
                        rows.Add(row); row = new List<string>();
                    }
                    else field.Append(c);
                }
            }
            if (field.Length > 0 || row.Count > 0)       // dong cuoi khong co \n
            { row.Add(field.ToString()); rows.Add(row); }
            return rows;
        }

        // Doc file, kiem tra header, tra ve cac dong du lieu (khong gom header).
        // File chua co = chua co du lieu. File sai header = nem loi (KHONG tra rong).
        public static List<string[]> ReadRows(string path, string[] expectedHeader)
        {
            if (!File.Exists(path)) return new List<string[]>();

            // ReadAllText tu nhan ra va bo BOM neu file duoc luu kieu UTF-8 co BOM
            var rows = ParseText(File.ReadAllText(path, Encoding.UTF8));
            if (rows.Count == 0) return new List<string[]>();

            if (!rows[0].SequenceEqual(expectedHeader))
                throw new InvalidDataException($"Header sai trong {Path.GetFileName(path)}");

            return rows.Skip(1)
                       .Where(r => !(r.Count == 1 && r[0] == ""))   // bo dong trong
                       .Select(r => r.ToArray())
                       .ToList();
        }

        // Boc ngoac kep neu o co dau phay, nhay kep hoac xuong dong
        public static string Escape(string s)
        {
            if (s == null) return "";
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        // Ghi ra file tam truoc, thanh cong moi thay file chinh.
        // UTF-8 khong BOM de ben Java doc khong bi ky tu la o dau header.
        public static void WriteRows(string path, string[] header, IEnumerable<string[]> rows)
        {
            string temp = path + ".tmp";
            using (var w = new StreamWriter(temp, false, new UTF8Encoding(false)))
            {
                w.WriteLine(string.Join(",", header.Select(Escape)));
                foreach (var r in rows)
                    w.WriteLine(string.Join(",", r.Select(Escape)));
            }
            File.Move(temp, path, true);
        }
    }
}
