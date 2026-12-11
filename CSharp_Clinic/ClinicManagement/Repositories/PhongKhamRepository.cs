using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class PhongKhamRepository : IRepository<PhongKham>
    {
        private static readonly string[] Header = { "MaPhong", "TenPhong", "LoaiPhong", "MaKhoa", "TrangThai" };
        private readonly string path = DataPath.Get("PhongKham.csv");
        private readonly List<PhongKham> danhSach;

        public PhongKhamRepository()
        {
            danhSach = CsvLoader.Load(path, Header,
                c => new PhongKham(c[0], c[1], c[2], c[3], c[4]));
        }

        public List<PhongKham> GetAll() => new List<PhongKham>(danhSach);

        public PhongKham GetById(string id) => danhSach.FirstOrDefault(p => p.MaPhong == id);

        public void Add(PhongKham phong)
        {
            danhSach.Add(phong);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(phong); throw; }
        }

        public void Update(PhongKham phong)
        {
            int i = danhSach.FindIndex(p => p.MaPhong == phong.MaPhong);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay phong {phong.MaPhong}");
            PhongKham cu = danhSach[i];
            danhSach[i] = phong;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(p => p.MaPhong == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay phong {id}");
            PhongKham cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<PhongKham> list)
        {
            CsvHelper.WriteRows(path, Header,
                list.Select(p => new[] { p.MaPhong, p.TenPhong, p.LoaiPhong, p.MaKhoa, p.TrangThai }));
        }
    }
}
