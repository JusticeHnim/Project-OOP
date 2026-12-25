using System;
using System.Collections.Generic;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class KhoaRepository : IRepository<Khoa>
    {
        private static readonly string[] Header = { "MaKhoa", "TenKhoa", "MoTa", "SoDienThoai" };
        private readonly string path = DataPath.Get("Khoa.csv");
        private readonly List<Khoa> danhSach = new List<Khoa>();

        public KhoaRepository()
        {
            List<string[]> cacDong = CsvHelper.ReadRows(path, Header);
            for (int i = 0; i < cacDong.Count; i++)
            {
                string[] c = cacDong[i];
                try
                {
                    Khoa khoa = new Khoa(c[0], c[1], c[2], c[3]);
                    danhSach.Add(khoa);
                }
                catch (Exception ex)
                {
                    throw new Exception("Loi doc Khoa.csv, dong du lieu thu " + (i + 1) + ": " + ex.Message);
                }
            }
        }

        public List<Khoa> GetAll()
        {
            return new List<Khoa>(danhSach);
        }

        public Khoa GetById(string id)
        {
            foreach (Khoa k in danhSach)
            {
                if (k.MaKhoa == id)
                    return k;
            }
            return null;
        }

        public void Add(Khoa khoa)
        {
            danhSach.Add(khoa);
            try
            {
                SaveAll(danhSach);
            }
            catch
            {
                // Ghi file loi thi go ra khoi danhSach de khong bi lech voi file.
                danhSach.Remove(khoa);
                throw;
            }
        }

        public void Update(Khoa khoaMoi)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaKhoa == khoaMoi.MaKhoa)
                {
                    Khoa cu = danhSach[i];
                    danhSach[i] = khoaMoi;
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
            throw new Exception("Khong tim thay khoa: " + khoaMoi.MaKhoa);
        }

        public void Delete(string id)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaKhoa == id)
                {
                    Khoa cu = danhSach[i];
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
            throw new Exception("Khong tim thay khoa: " + id);
        }

        public void SaveAll(List<Khoa> list)
        {
            List<string[]> rows = new List<string[]>();
            foreach (Khoa k in list)
            {
                string[] dong = new string[] { k.MaKhoa, k.TenKhoa, k.MoTa, k.SoDienThoai };
                rows.Add(dong);
            }
            CsvHelper.WriteRows(path, Header, rows);
        }
    }
}