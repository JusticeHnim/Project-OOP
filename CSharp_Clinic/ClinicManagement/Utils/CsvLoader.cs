using System;
using System.Collections.Generic;
using System.IO;

namespace ClinicManagement.Utils
{
    // Doc file CSV roi bien moi dong thanh mot object.
    // build la "mot ham nhan vao mot dong CSV (string[]) va tra ve object".
    // Neu mot dong loi, bao ro ten file va dong thu may, KHONG tra ve danh sach rong.
    public static class CsvLoader
    {
        public static List<T> Load<T>(string path, string[] header, Func<string[], T> build)
        {
            var list = new List<T>();
            int n = 0;
            foreach (string[] c in CsvHelper.ReadRows(path, header))
            {
                n++;
                try
                {
                    if (c.Length != header.Length)
                        throw new InvalidDataException($"can {header.Length} cot, dong co {c.Length} cot");
                    list.Add(build(c));
                }
                catch (Exception e) when (e is FormatException || e is OverflowException ||
                                          e is InvalidDataException || e is ArgumentException)
                {
                    throw new InvalidDataException(
                        $"{Path.GetFileName(path)}, dong du lieu thu {n}: {e.Message}", e);
                }
            }
            return list;
        }
    }
}
