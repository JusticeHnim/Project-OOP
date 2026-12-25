using System;
using System.Collections.Generic;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class LichLamViecRepository : IRepository<LichLamViec>
    {
        private static readonly string[] Header =
        {
            "MaLich", "MaNhanVien", "MaPhong", "NgayLam",
            "GioBatDau", "GioKetThuc", "CaLam", "TrangThai"
        };
        private readonly string path = DataPath.Get("LichLamViec.csv");
        private readonly List<LichLamViec> danhSach = new List<LichLamViec>();

        public LichLamViecRepository()
        {
            List<string[]> cacDong = CsvHelper.ReadRows(path, Header);
            for (int i = 0; i < cacDong.Count; i++)
            {
                string[] c = cacDong[i];
                try
                {
                    DateTime ngayLam = CsvConvert.ToDate(c[3]);
                    TimeSpan gioBatDau = CsvConvert.ToTime(c[4]);
                    TimeSpan gioKetThuc = CsvConvert.ToTime(c[5]);

                    LichLamViec lich = new LichLamViec(
                        c[0], c[1], c[2], ngayLam, gioBatDau, gioKetThuc, c[6], c[7]
                    );
                    danhSach.Add(lich);
                }
                catch (Exception ex)
                {
                    throw new Exception("Loi doc LichLamViec.csv, dong du lieu thu " + (i + 1) + ": " + ex.Message);
                }
            }
        }

        public List<LichLamViec> GetAll()
        {
            return new List<LichLamViec>(danhSach);
        }

        public LichLamViec GetById(string id)
        {
            foreach (LichLamViec l in danhSach)
            {
                if (l.MaLich == id)
                    return l;
            }
            return null;
        }

        public void Add(LichLamViec lich)
        {
            danhSach.Add(lich);
            try
            {
                SaveAll(danhSach);
            }
            catch
            {
                danhSach.Remove(lich);
                throw;
            }
        }

        public void Update(LichLamViec lichMoi)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaLich == lichMoi.MaLich)
                {
                    LichLamViec cu = danhSach[i];
                    danhSach[i] = lichMoi;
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
            throw new Exception("Khong tim thay lich: " + lichMoi.MaLich);
        }

        public void Delete(string id)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaLich == id)
                {
                    LichLamViec cu = danhSach[i];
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
            throw new Exception("Khong tim thay lich: " + id);
        }

        public void SaveAll(List<LichLamViec> list)
        {
            List<string[]> rows = new List<string[]>();
            foreach (LichLamViec l in list)
            {
                string[] dong = new string[]
                {
                    l.MaLich,
                    l.MaNhanVien,
                    l.MaPhong,
                    CsvConvert.FromDate(l.NgayLam),
                    CsvConvert.FromTime(l.GioBatDau),
                    CsvConvert.FromTime(l.GioKetThuc),
                    l.CaLam,
                    l.TrangThai
                };
                rows.Add(dong);
            }
            CsvHelper.WriteRows(path, Header, rows);
        }
    }
}