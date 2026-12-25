<<<<<<< HEAD
using System;
=======
﻿using System;
>>>>>>> cc34c7d43a4754a1d21099404532b3f1320eafd3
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
<<<<<<< HEAD
}
=======
}
>>>>>>> cc34c7d43a4754a1d21099404532b3f1320eafd3
