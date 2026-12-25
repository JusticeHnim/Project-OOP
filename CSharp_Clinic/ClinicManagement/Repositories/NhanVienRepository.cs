using System;
using System.Collections.Generic;
using ClinicManagement.Interfaces;
using ClinicManagement.Models;
using ClinicManagement.Utils;

namespace ClinicManagement.Repositories
{
    // Mot file NhanVien.csv luu chung 3 loai nhan vien (18 cot):
    //   cot 0..10  : thong tin chung
    //   cot 11..13 : rieng cua BacSi
    //   cot 14..15 : rieng cua YTa
    //   cot 16..17 : rieng cua NhanVienTiepNhan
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
        private readonly List<NhanVien> danhSach = new List<NhanVien>();

        public NhanVienRepository()
        {
            List<string[]> cacDong = CsvHelper.ReadRows(path, Header);
            for (int i = 0; i < cacDong.Count; i++)
            {
                try
                {
                    NhanVien nv = TaoNhanVien(cacDong[i]);
                    danhSach.Add(nv);
                }
                catch (Exception ex)
                {
                    throw new Exception("Loi doc NhanVien.csv, dong du lieu thu " + (i + 1) + ": " + ex.Message);
                }
            }
        }

        // Doi 1 dong CSV thanh object BacSi, YTa hoac NhanVienTiepNhan (da hinh).
        private NhanVien TaoNhanVien(string[] c)
        {
            string ma = c[0];
            string loai = c[1];
            string hoTen = c[2];
            DateTime ngaySinh = CsvConvert.ToDate(c[3]);
            Nguoi.Sex gioiTinh = CsvConvert.ToGioiTinh(c[4]);
            string sdt = c[5];
            string diaChi = c[6];
            DateTime ngayVaoLam = CsvConvert.ToDate(c[7]);
            decimal luong = CsvConvert.ToDecimal(c[8]);
            string maKhoa = c[9];
            string trangThai = c[10];

            if (loai == "BACSI")
            {
                return new BacSi(
                    ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                    ngayVaoLam, luong, maKhoa, trangThai,
                    c[11], c[12], c[13]
                );
            }
            else if (loai == "YTA")
            {
                return new YTa(
                    ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                    ngayVaoLam, luong, maKhoa, trangThai,
                    c[14], c[15]
                );
            }
            else if (loai == "TIEPNHAN")
            {
                return new NhanVienTiepNhan(
                    ma, hoTen, ngaySinh, gioiTinh, sdt, diaChi,
                    ngayVaoLam, luong, maKhoa, trangThai,
                    c[16], c[17]
                );
            }
            else
            {
                throw new Exception("LoaiNhanVien khong hop le: " + loai);
            }
        }

        // Doi 1 object NhanVien thanh 1 dong CSV 18 cot.
        private string[] ToRow(NhanVien nv)
        {
            string[] r = new string[Header.Length];
            for (int i = 0; i < r.Length; i++)
            {
                r[i] = ""; // Mac dinh cac cot khong dung toi de rong.
            }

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

            if (nv is BacSi)
            {
                BacSi bs = (BacSi)nv;
                r[1] = "BACSI";
                r[11] = bs.ChuyenMon;
                r[12] = bs.SoChungChiHanhNghe;
                r[13] = bs.HocVi;
            }
            else if (nv is YTa)
            {
                YTa yta = (YTa)nv;
                r[1] = "YTA";
                r[14] = yta.TrinhDo;
                r[15] = yta.ChungChi;
            }
            else if (nv is NhanVienTiepNhan)
            {
                NhanVienTiepNhan tn = (NhanVienTiepNhan)nv;
                r[1] = "TIEPNHAN";
                r[16] = tn.QuayTiepNhan;
                r[17] = tn.CaLamViec;
            }
            else
            {
                throw new Exception("Loai nhan vien khong xac dinh.");
            }

            return r;
        }

        public List<NhanVien> GetAll()
        {
            return new List<NhanVien>(danhSach);
        }

        public NhanVien GetById(string id)
        {
            foreach (NhanVien nv in danhSach)
            {
                if (nv.MaNguoi == id)
                    return nv;
            }
            return null;
        }

        public void Add(NhanVien nv)
        {
            danhSach.Add(nv);
            try
            {
                SaveAll(danhSach);
            }
            catch
            {
                danhSach.Remove(nv);
                throw;
            }
        }

        public void Update(NhanVien nvMoi)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaNguoi == nvMoi.MaNguoi)
                {
                    NhanVien cu = danhSach[i];
                    danhSach[i] = nvMoi;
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
            throw new Exception("Khong tim thay nhan vien: " + nvMoi.MaNguoi);
        }

        public void Delete(string id)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (danhSach[i].MaNguoi == id)
                {
                    NhanVien cu = danhSach[i];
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
            throw new Exception("Khong tim thay nhan vien: " + id);
        }

        public void SaveAll(List<NhanVien> list)
        {
            List<string[]> rows = new List<string[]>();
            foreach (NhanVien nv in list)
            {
                rows.Add(ToRow(nv));
            }
            CsvHelper.WriteRows(path, Header, rows);
        }
    }
}