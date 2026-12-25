using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ClinicManagement.Utils
{
    public static class CsvHelper
    {
        public static List<string[]> ReadRows(string path, string[] expectedHeader)
        {
            List<string[]> ketQua = new List<string[]>();

            // File chua ton tai thi coi nhu chua co du lieu.
            if (!File.Exists(path))
                return ketQua;

            string text = File.ReadAllText(path, Encoding.UTF8);
            List<List<string>> rows = ParseText(text);

            if (rows.Count == 0)
                return ketQua;

            // 1. Kiem tra dong dau tien (header) co dung so cot va ten cot khong.
            List<string> headerTrongFile = rows[0];
            if (headerTrongFile.Count != expectedHeader.Length)
                throw new Exception("Header sai so cot trong file " + Path.GetFileName(path));

            for (int i = 0; i < expectedHeader.Length; i++)
            {
                if (headerTrongFile[i] != expectedHeader[i])
                    throw new Exception("Header sai ten cot trong file " + Path.GetFileName(path));
            }

            // 2. Doc tu dong thu 2 tro di (bo header).
            for (int i = 1; i < rows.Count; i++)
            {
                List<string> dong = rows[i];

                // Bo qua dong trong.
                if (dong.Count == 1 && dong[0] == "")
                    continue;

                if (dong.Count != expectedHeader.Length)
                {
                    throw new Exception(
                        Path.GetFileName(path) + ", dong du lieu thu " + i +
                        ": can " + expectedHeader.Length + " cot nhung co " + dong.Count + " cot."
                    );
                }

                ketQua.Add(dong.ToArray());
            }

            return ketQua;
        }

        public static void WriteRows(string path, string[] header, List<string[]> rows)
        {
            string temp = path + ".tmp";

            // UTF8Encoding(false): UTF-8 khong BOM de ben TV3 doc khong bi dinh ky tu la.
            // Khoi "using" tu dong dong file sau khi ghi xong.
            using (StreamWriter writer = new StreamWriter(temp, false, new UTF8Encoding(false)))
            {
                writer.WriteLine(JoinRow(header));

                foreach (string[] row in rows)
                {
                    writer.WriteLine(JoinRow(row));
                }
            }

            // Ghi xong file tam moi thay file chinh (true = cho phep ghi de).
            File.Move(temp, path, true);
        }

        // Boc ngoac kep neu gia tri co dau phay, ngoac kep hoac xuong dong.
        public static string Escape(string s)
        {
            if (s == null)
                return "";

            if (s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }

            return s;
        }

        // Noi cac o trong 1 dong thanh 1 chuoi cach nhau boi dau phay.
        private static string JoinRow(string[] cells)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0)
                    sb.Append(',');
                sb.Append(Escape(cells[i]));
            }
            return sb.ToString();
        }

        // Doc tung ky tu trong file; bien inQuotes nho xem co dang o trong dau "..." hay khong.
        private static List<List<string>> ParseText(string text)
        {
            List<List<string>> rows = new List<List<string>>();
            List<string> row = new List<string>();
            StringBuilder field = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        // "" la mot dau " nam ben trong o du lieu.
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        row.Add(field.ToString());
                        field.Clear();
                    }
                    else if (c == '\r')
                    {
                        // Bo qua \r trong xuong dong Windows (\r\n).
                    }
                    else if (c == '\n')
                    {
                        row.Add(field.ToString());
                        field.Clear();
                        rows.Add(row);
                        row = new List<string>();
                    }
                    else
                    {
                        field.Append(c);
                    }
                }
            }

            if (inQuotes)
                throw new Exception("File CSV bi loi: thieu dau ngoac kep dong.");

            // Lay not dong cuoi neu file khong ket thuc bang xuong dong.
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }

            return rows;
        }
    }
}