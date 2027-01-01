using System;
using System.IO;

namespace ClinicManagement.Utils
{
    // Tim thu muc SharedData bang cach di nguoc len tung thu muc cha
    // (khong viet cung duong dan D:\... vi may khac dat project cho khac).
    public static class DataPath
    {
        public static string Get(string fileName)
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string shared = Path.Combine(dir.FullName, "SharedData");
                if (Directory.Exists(shared))
                    return Path.Combine(shared, fileName);
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("Khong tim thay thu muc SharedData");
        }
    }
}
