using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class KhoaRepository : IRepository<Khoa>
    {
        private static readonly string[] Header = { "MaKhoa", "TenKhoa", "MoTa", "SoDienThoai" };
        private readonly string path = DataPath.Get("Khoa.csv");
        private readonly List<Khoa> danhSach;

        public KhoaRepository()
        {
            // Doc loi thi nem ngoai le ngay, repository khong duoc tao ra
            // => khong bao gio ghi de file bang danh sach rong.
            danhSach = CsvLoader.Load(path, Header,
                c => new Khoa(c[0], c[1], c[2], c[3]));          // dong CSV -> object
        }

        public List<Khoa> GetAll() => new List<Khoa>(danhSach);   // tra ban sao

        public Khoa GetById(string id) => danhSach.FirstOrDefault(k => k.MaKhoa == id);

        public void Add(Khoa khoa)
        {
            danhSach.Add(khoa);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(khoa); throw; }               // ghi loi thi hoan tac
        }

        public void Update(Khoa khoa)
        {
            int i = danhSach.FindIndex(k => k.MaKhoa == khoa.MaKhoa);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay khoa {khoa.MaKhoa}");
            Khoa cu = danhSach[i];
            danhSach[i] = khoa;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(k => k.MaKhoa == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay khoa {id}");
            Khoa cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<Khoa> list)
        {
            CsvHelper.WriteRows(path, Header,
                list.Select(k => new[] { k.MaKhoa, k.TenKhoa, k.MoTa, k.SoDienThoai })); // object -> dong CSV
        }
    }
}
