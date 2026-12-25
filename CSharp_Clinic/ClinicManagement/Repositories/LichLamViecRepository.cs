using System.Collections.Generic;
using System.Linq;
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
        private readonly List<LichLamViec> danhSach;

        public LichLamViecRepository()
        {
            danhSach = CsvLoader.Load(path, Header, c => new LichLamViec(
                c[0], c[1], c[2],
                CsvConvert.ToDate(c[3]),      // chu "2026-12-10" -> DateTime
                CsvConvert.ToTime(c[4]),      // chu "08:00:00"   -> TimeSpan
                CsvConvert.ToTime(c[5]),
                c[6], c[7]));
        }

        public List<LichLamViec> GetAll() => new List<LichLamViec>(danhSach);

        public LichLamViec GetById(string id) => danhSach.FirstOrDefault(l => l.MaLich == id);

        public void Add(LichLamViec lich)
        {
            danhSach.Add(lich);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(lich); throw; }
        }

        public void Update(LichLamViec lich)
        {
            int i = danhSach.FindIndex(l => l.MaLich == lich.MaLich);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay lich {lich.MaLich}");
            LichLamViec cu = danhSach[i];
            danhSach[i] = lich;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(l => l.MaLich == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay lich {id}");
            LichLamViec cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<LichLamViec> list)
        {
            CsvHelper.WriteRows(path, Header, list.Select(l => new[]
            {
                l.MaLich, l.MaNhanVien, l.MaPhong,
                CsvConvert.FromDate(l.NgayLam),       // DateTime -> "2026-12-10"
                CsvConvert.FromTime(l.GioBatDau),     // TimeSpan -> "08:00:00"
                CsvConvert.FromTime(l.GioKetThuc),
                l.CaLam, l.TrangThai
            }));
        }
    }
}
