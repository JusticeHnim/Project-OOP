using System;

namespace ClinicManagement.Menus
{
    public class MainMenu
    {
        private readonly NhanVienMenu nvMenu;
        private readonly KhoaMenu khoaMenu;
        private readonly PhongKhamMenu phongMenu;
        private readonly LichLamViecMenu lichMenu;

        public MainMenu(NhanVienMenu nvMenu, KhoaMenu khoaMenu, PhongKhamMenu phongMenu, LichLamViecMenu lichMenu)
        {
            this.nvMenu = nvMenu;
            this.khoaMenu = khoaMenu;
            this.phongMenu = phongMenu;
            this.lichMenu = lichMenu;
        }

        public void HienThi()
        {
            while (true)
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine("  HE THONG QUAN LY PHONG KHAM  ");
                Console.WriteLine("===============================");
                Console.WriteLine("1. Quan ly nhan vien");
                Console.WriteLine("2. Quan ly khoa");
                Console.WriteLine("3. Quan ly phong kham");
                Console.WriteLine("4. Quan ly lich lam viec");
                Console.WriteLine("5. Quan ly benh nhan (TV2)");
                Console.WriteLine("6. Quan ly phieu kham (TV2)");
                Console.WriteLine("7. Quan ly chan doan (TV2)");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");
                string chon = (Console.ReadLine() ?? "").Trim();

                switch (chon)
                {
                    case "1": nvMenu.HienThi(); break;
                    case "2": khoaMenu.HienThi(); break;
                    case "3": phongMenu.HienThi(); break;
                    case "4": lichMenu.HienThi(); break;
                    case "5":
                    case "6":
                    case "7":
                        Console.WriteLine("Chuc nang nay do Thanh vien 2 phu trach (chua ghep).");
                        break;
                    case "0":
                        Console.WriteLine("Tam biet!");
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            }
        }
    }
}