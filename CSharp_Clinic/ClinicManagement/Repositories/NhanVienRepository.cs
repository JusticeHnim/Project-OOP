using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;
using Sex = ClinicManagement.Models.Nguoi.Sex;

namespace ClinicManagement.Repositories
{
    // Mot file NhanVien.csv chua ca 3 loai (BACSI, YTA, TIEPNHAN), 18 cot dung chung.
    // Cot khong thuoc loai do de trong.
    //   cot 0..10  : chung (MaNV, LoaiNhanVien, HoTen ... TrangThai)
    //   cot 11..13 : chi cua bac si      (ChuyenMon, SoChungChiHanhNghe, HocVi)
    //   cot 14..15 : chi cua y ta        (TrinhDo, ChungChi)
    //   cot 16..17 : chi cua tiep nhan   (QuayTiepNhan, CaLamViec)
    public class NhanVienRepository : IRepository<NhanVien>
    {
        private static readonly string[] Header =
        {
            "MaNV", "LoaiNhanVien", "HoTen", "NgaySinh", "GioiTinh", "SoDienThoai", "DiaChi",
            "NgayVaoLam", "LuongCoBan", "MaKhoa", "TrangThai",
            "ChuyenMon", "SoChungChiHanhNghe", "HocVi",
            "TrinhDo", "ChungChi",
            "QuayTiepNhan", "CaLamViec"
        };
        private readonly string path = DataPath.Get("NhanVien.csv");
        private readonly List<NhanVien> danhSach;

        public NhanVienRepository()
        {
            danhSach = CsvLoader.Load(path, Header, TaoNhanVien);
        }

        // ---------- dong CSV -> object ----------
        private static NhanVien TaoNhanVien(string[] c)
        {
            string ma = c[0];
            string hoTen = c[2];
            DateTime ngaySinh = CsvConvert.ToDate(c[3]);
            Sex gt = CsvConvert.ToGioiTinh(c[4]);
            string sdt = c[5];
            string diaChi = c[6];
            DateTime ngayVaoLam = CsvConvert.ToDate(c[7]);
            decimal luong = CsvConvert.ToDecimal(c[8]);
            string maKhoa = c[9];
            string trangThai = c[10];

            // Doc cot 1 de biet phai new loai nao. Ham tra kieu NhanVien (cha)
            // nhung ben trong new ra BacSi/YTa/NhanVienTiepNhan (con): day la da hinh.
            switch (c[1])
            {
                case "BACSI":
                    return new BacSi(ma, hoTen, ngaySinh, gt, sdt, diaChi, ngayVaoLam, luong,
                                     maKhoa, trangThai, c[11], c[12], c[13]);
                case "YTA":
                    return new YTa(ma, hoTen, ngaySinh, gt, sdt, diaChi, ngayVaoLam, luong,
                                   maKhoa, trangThai, c[14], c[15]);
                case "TIEPNHAN":
                    return new NhanVienTiepNhan(ma, hoTen, ngaySinh, gt, sdt, diaChi, ngayVaoLam, luong,
                                                maKhoa, trangThai, c[16], c[17]);
                default:
                    throw new InvalidDataException($"LoaiNhanVien khong hop le: '{c[1]}'");
            }
        }

        // ---------- object -> dong CSV ----------
        private static string[] ToRow(NhanVien nv)
        {
            string[] r = new string[Header.Length];
            Array.Fill(r, "");                                  // mac dinh moi cot trong

            r[0] = nv.MaNguoi;
            r[2] = nv.HoTen;
            r[3] = CsvConvert.FromDate(nv.NgaySinh);
            r[4] = nv.GioiTinh.ToString();
            r[5] = nv.SoDienThoai;
            r[6] = nv.DiaChi;
            r[7] = CsvConvert.FromDate(nv.NgayVaoLam);
            r[8] = CsvConvert.FromDecimal(nv.LuongCoBan);
            r[9] = nv.MaKhoa;
            r[10] = nv.TrangThai;

            // "nv that ra la loai nao?" -> dien dung nhom cot cua loai do
            switch (nv)
            {
                case BacSi b:
                    r[1] = "BACSI";
                    r[11] = b.ChuyenMon;
                    r[12] = b.SoChungChiHanhNghe;
                    r[13] = b.HocVi;
                    break;
                case YTa y:
                    r[1] = "YTA";
                    r[14] = y.TrinhDo;
                    r[15] = y.ChungChi;
                    break;
                case NhanVienTiepNhan t:
                    r[1] = "TIEPNHAN";
                    r[16] = t.QuayTiepNhan;
                    r[17] = t.CaLamViec;
                    break;
                default:
                    throw new InvalidDataException("Loai nhan vien khong biet: " + nv.GetType().Name);
            }
            return r;
        }

        // ---------- 6 ham chung ----------
        public List<NhanVien> GetAll() => new List<NhanVien>(danhSach);

        public NhanVien GetById(string id) => danhSach.FirstOrDefault(n => n.MaNguoi == id);

        public void Add(NhanVien nv)
        {
            danhSach.Add(nv);
            try { SaveAll(danhSach); }
            catch { danhSach.Remove(nv); throw; }
        }

        public void Update(NhanVien nv)
        {
            int i = danhSach.FindIndex(n => n.MaNguoi == nv.MaNguoi);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay nhan vien {nv.MaNguoi}");
            NhanVien cu = danhSach[i];
            danhSach[i] = nv;
            try { SaveAll(danhSach); }
            catch { danhSach[i] = cu; throw; }
        }

        public void Delete(string id)
        {
            int i = danhSach.FindIndex(n => n.MaNguoi == id);
            if (i < 0) throw new KeyNotFoundException($"Khong tim thay nhan vien {id}");
            NhanVien cu = danhSach[i];
            danhSach.RemoveAt(i);
            try { SaveAll(danhSach); }
            catch { danhSach.Insert(i, cu); throw; }
        }

        public void SaveAll(List<NhanVien> list)
        {
            CsvHelper.WriteRows(path, Header, list.Select(ToRow));
        }
    }
}
