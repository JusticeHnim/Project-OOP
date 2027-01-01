using System;
using System.Text;
using ClinicManagement.Menus;
using ClinicManagement.Repositories;
using ClinicManagement.Services;

namespace ClinicManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                KhoaRepository khoaRepo = new KhoaRepository();
                PhongKhamRepository phongRepo = new PhongKhamRepository();
                NhanVienRepository nvRepo = new NhanVienRepository();
                LichLamViecRepository lichRepo = new LichLamViecRepository();

                KhoaService khoaService = new KhoaService(khoaRepo, nvRepo, phongRepo);
                PhongKhamService phongService = new PhongKhamService(phongRepo, khoaRepo, lichRepo);
                NhanVienService nvService = new NhanVienService(nvRepo, khoaRepo, lichRepo);
                LichLamViecService lichService = new LichLamViecService(lichRepo, nvRepo, phongRepo);

                KhoaMenu khoaMenu = new KhoaMenu(khoaService);
                PhongKhamMenu phongMenu = new PhongKhamMenu(phongService);
                NhanVienMenu nvMenu = new NhanVienMenu(nvService);
                LichLamViecMenu lichMenu = new LichLamViecMenu(lichService);

                MainMenu mainMenu = new MainMenu(nvMenu, khoaMenu, phongMenu, lichMenu);
                mainMenu.HienThi();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi khoi dong chuong trinh: " + ex.Message);
                Console.Write("Nhan Enter de thoat...");
                Console.ReadLine();
            }
        }
    }
}
