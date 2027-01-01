using System.Collections.Generic;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    public class BenhNhanRepository : IRepository<BenhNhan>
    {
        private static readonly string[] Header = { "MaBN", "HoTen", "NgaySinh", "GioiTinh", "SoDienThoai", "DiaChi", "MaBaoHiemYTe", "TienSuBenh", "DiUng", "NgayDangKy" };
        private readonly string path = DataPath.Get("BenhNhan.csv");
        private readonly List<BenhNhan> danhSach;

        public BenhNhanRepository()
        {
            danhSach = CsvLoader.Load(path, Header,
                c => new BenhNhan(c[0], c[1], CsvConvert.ToDate(c[2]), CsvConvert.ToGioiTinh(c[3]), c[4], c[5], c[6], c[7], c[8], CsvConvert.ToDate(c[9])));
        }

        public List<BenhNhan> GetAll() => new List<BenhNhan>(danhSach);

        public BenhNhan GetById(string id) => danhSach.FirstOrDefault(bn => bn.MaNguoi == id);

        public void Add(BenhNhan benhNhan)
        {
            danhSach.Add(benhNhan);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(benhNhan); throw; }
        }

        public void Update(BenhNhan benhNhan)
        {
            int i = danhSach.FindIndex(bn => bn.MaNguoi == benhNhan.MaNguoi);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay benh nhan {benhNhan.MaNguoi}");
            BenhNhan cu = danhSach[i];
            danhSach[i] = benhNhan;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(bn => bn.MaNguoi == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay benh nhan {id}");
            BenhNhan cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<BenhNhan> list)
        {
            CsvHelper.WriteRows(path, Header,
                list.Select(bn => new[] { bn.MaNguoi, bn.HoTen, CsvConvert.FromDate(bn.NgaySinh), bn.GioiTinh.ToString(), bn.SoDienThoai, bn.DiaChi, bn.MaBaoHiemYTe, bn.TienSuBenh, bn.DiUng, CsvConvert.FromDate(bn.NgayDangKy) }));
        }
    }
}