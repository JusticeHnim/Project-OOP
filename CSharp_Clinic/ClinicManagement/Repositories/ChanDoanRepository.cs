using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class ChanDoanRepository : IRepository<ChanDoan>
    {
        private static readonly string[] Header = { "MaChanDoan", "MaPhieu", "TrieuChung", "KetQuaKham", "TenBenh", "GhiChu" };
        private readonly string path = DataPath.Get("ChanDoan.csv");
        private readonly List<ChanDoan> danhSach;

        public ChanDoanRepository()
        {
            danhSach = CsvLoader.Load(path, Header,
            // c[0] ?
                c => new ChanDoan(c[0], c[3], c[4], c[5], c[6], c[7]));
        }

        public List<ChanDoan> GetAll() => new List<ChanDoan>(danhSach);

        public ChanDoan GetById(string id) => danhSach.FirstOrDefault(cd => cd.MaChanDoan == id);

        public void Add(ChanDoan chanDoan)
        {
            danhSach.Add(chanDoan);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(chanDoan); throw; }
        }

        public void Update(ChanDoan chanDoan)
        {
            int i = danhSach.FindIndex(cd => cd.MaChanDoan == chanDoan.MaChanDoan);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay chan doan {chanDoan.MaChanDoan}");
            ChanDoan cu = danhSach[i];
            danhSach[i] = chanDoan;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(cd => cd.MaChanDoan == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay chan doan {id}");
            ChanDoan cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<ChanDoan> list)
        {
            CsvHelper.WriteRows(path, Header,
                list.Select(cd => new[] { cd.MaChanDoan, cd.MaPhieu, cd.TrieuChung, cd.KetQuaKham, cd.TenBenh, cd.GhiChu }));
        }
    }
}