using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class PhieuKhamRepository : IRepository<PhieuKham>
    {
        private static readonly string[] Header = { "MaPhieu", "MaBenhNhan", "MaBacSi", "MaKhoa", "MaPhong", "NgayKham", "LyDoKham", "TrangThai" };
        private readonly string path = DataPath.Get("PhieuKham.csv");
        private readonly List<PhieuKham> danhSach;

        public PhieuKhamRepository()
        {
            danhSach = CsvLoader.Load(path, Header,
            // c[0]?
                c => new PhieuKham(c[0], c[3], c[4], c[5], c[6], CsvConvert.ToDate(c[7]), c[8], c[9]));
        }

        public List<PhieuKham> GetAll() => new List<PhieuKham>(danhSach);

        public PhieuKham GetById(string id) => danhSach.FirstOrDefault(pk => pk.MaPhieu == id);

        public void Add(PhieuKham phieuKham)
        {
            danhSach.Add(phieuKham);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(phieuKham); throw; }
        }

        public void Update(PhieuKham phieuKham)
        {
            int i = danhSach.FindIndex(pk => pk.MaPhieu == phieuKham.MaPhieu);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay phieu kham {phieuKham.MaPhieu}");
            PhieuKham cu = danhSach[i];
            danhSach[i] = phieuKham;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(pk => pk.MaPhieu == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay phieu kham {id}");
            PhieuKham cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<PhieuKham> list)
        {
            CsvHelper.WriteRows(path, Header,
                list.Select(pk => new[] { pk.MaPhieu, pk.MaBenhNhan, pk.MaBacSi, pk.MaKhoa, pk.MaPhong, CsvConvert.FromDate(pk.NgayKham), pk.LyDoKham, pk.TrangThai }));
        }
    }
}