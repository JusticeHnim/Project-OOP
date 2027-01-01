using System;
using System.Collections.Generic;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class PhongKhamRepository : IRepository<PhongKham>
    {
        private static readonly string[] Header = { "MaPhong", "TenPhong", "LoaiPhong", "MaKhoa", "TrangThai" };
        private readonly string path = DataPath.Get("PhongKham.csv");
        private readonly List<PhongKham> danhSach = new List<PhongKham>();

        public PhongKhamRepository()
        {
            List<string[]> cacDong = CsvHelper.ReadRows(path, Header);
            for (int i = 0; i < cacDong.Count; i++)
            {
                string[] c = cacDong[i];
                try
                {
                    PhongKham phong = new PhongKham(c[0], c[1], c[2], c[3], c[4]);
                    danhSach.Add(phong);
                }
                catch (Exception ex)
                {
                    throw new Exception("Loi doc PhongKham.csv, dong du lieu thu " + (i + 1) + ": " + ex.Message);
                }
            }
        }

        public List<PhongKham> GetAll()
        {
            return new List<PhongKham>(danhSach);
        }

        public PhongKham GetById(string id)
        {
            foreach (PhongKham p in danhSach)
            {
                if (p.MaPhong == id)
                    return p;
            }
            return null;
        }

        public void Add(PhongKham phong)
        {
            danhSach.Add(phong);
            try
            {
                SaveAll(danhSach);
            }
            catch
            {
                danhSach.Remove(phong);
                throw;
            }
        }

        public void Update(PhongKham phongMoi)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaPhong == phongMoi.MaPhong)
                {
                    PhongKham cu = danhSach[i];
                    danhSach[i] = phongMoi;
                    try
                    {
                        SaveAll(danhSach);
                    }
                    catch
                    {
                        danhSach[i] = cu;
                        throw;
                    }
                    return;
                }
            }
            throw new Exception("Khong tim thay phong: " + phongMoi.MaPhong);
        }

        public void Delete(string id)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaPhong == id)
                {
                    PhongKham cu = danhSach[i];
                    danhSach.RemoveAt(i);
                    try
                    {
                        SaveAll(danhSach);
                    }
                    catch
                    {
                        danhSach.Insert(i, cu);
                        throw;
                    }
                    return;
                }
            }
            throw new Exception("Khong tim thay phong: " + id);
        }

        public void SaveAll(List<PhongKham> list)
        {
            List<string[]> rows = new List<string[]>();
            foreach (PhongKham p in list)
            {
                string[] dong = new string[] { p.MaPhong, p.TenPhong, p.LoaiPhong, p.MaKhoa, p.TrangThai };
                rows.Add(dong);
            }
            CsvHelper.WriteRows(path, Header, rows);
        }
    }
}