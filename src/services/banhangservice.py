from datetime import date, datetime
from decimal import Decimal
from src.models.donthuoc import DonThuoc, ChiTietDonThuoc
from src.models.hoadon import HoaDon, ChiTietHoaDon
from src.models.giaodich import ThanhToanTienMat, ThanhToanChuyenKhoan
from src.repositories.thuocrepository import ThuocRepository
from src.repositories.donthuocrepository import DonThuocRepository
from src.repositories.hoadonrepository import HoaDonRepository
from src.repositories.thanhtoanrepository import ThanhToanRepository
from src.repositories.phieukhamreader import PhieuKhamReader


class DonThuocService():
    def __init__(self, donthuocrepo: DonThuocRepository, thuocrepo: ThuocRepository, phieukhamreader: PhieuKhamReader):
        self.donthuocrepo = donthuocrepo
        self.thuocrepo = thuocrepo
        self.phieukhamreader = phieukhamreader

    def TaoDonThuoc(self, madon, maphieukham, ngayke, mabacsi):
        phieu = self.phieukhamreader.TimPhieuKham(maphieukham)
        if(phieu is None):
            raise ValueError("Ma phieu kham khong ton tai trong PhieuKham.csv")
        if(phieu["TrangThai"] == "DaHuy"):
            raise ValueError("Phieu kham da huy, khong lap don duoc")
        if(mabacsi and phieu["MaBacSi"] != mabacsi):
            raise ValueError("Ma bac si khong khop voi phieu kham")
        if(not mabacsi):
            mabacsi = phieu["MaBacSi"]
        for doncu in self.donthuocrepo.FindAll():
            if(doncu.maphieukham == maphieukham and doncu.trangthai != "DaHuy"):
                raise ValueError("Phieu kham nay da co don thuoc")
        don = DonThuoc(madon, maphieukham, ngayke, mabacsi, "ChoPhat")
        self.donthuocrepo.Save(don)
        return don

    def ThemChiTiet(self, madon, chitiet: ChiTietDonThuoc):
        don = self.donthuocrepo.FindById(madon)
        if(don is None):
            raise ValueError("Khong tim thay don thuoc")
        if(don.trangthai != "ChoPhat"):
            raise ValueError("Chi duoc them thuoc khi don dang ChoPhat")
        if(chitiet.madon != madon):
            raise ValueError("Ma don trong chi tiet khong khop")
        for ct in don.danhsachchitiet:
            if(ct.machitiet == chitiet.machitiet):
                raise ValueError("Ma chi tiet bi trung")
        thuoc = self.thuocrepo.FindById(chitiet.mathuoc)
        if(thuoc is None):
            raise ValueError("Thuoc khong ton tai")
        if(thuoc.KiemTraHetHan()):
            raise ValueError("Thuoc da het han su dung")
        if(not thuoc.KiemTraSoLuongTon(chitiet.soluong)):
            raise ValueError("So luong ton kho khong du")
        don.ThemChiTiet(chitiet)
        self.donthuocrepo.Update(don)

    def PhatThuoc(self, madon):
        don = self.donthuocrepo.FindById(madon)
        if(don is None):
            raise ValueError("Khong tim thay don thuoc")
        if(don.trangthai != "ChoPhat"):
            raise ValueError("Don thuoc khong o trang thai ChoPhat")
        if(len(don.danhsachchitiet) == 0):
            raise ValueError("Don thuoc chua co chi tiet thuoc nao")

        for ct in don.danhsachchitiet:
            thuoc = self.thuocrepo.FindById(ct.mathuoc)
            if(thuoc is None):
                raise ValueError(f"Thuoc {ct.mathuoc} khong ton tai")
            if(thuoc.KiemTraHetHan()):
                raise ValueError(f"Thuoc {thuoc.tenthuoc} da het han")
            if(not thuoc.KiemTraSoLuongTon(ct.soluong)):
                raise ValueError(f"Thuoc {thuoc.tenthuoc} khong du ton kho")

        for ct in don.danhsachchitiet:
            thuoc = self.thuocrepo.FindById(ct.mathuoc)
            thuoc.soluongton = thuoc.soluongton - ct.soluong

        self.thuocrepo.SaveAll()
        don.CapNhatTrangThai("DaPhat")
        self.donthuocrepo.Update(don)

    def HuyDonThuoc(self, madon):
        don = self.donthuocrepo.FindById(madon)
        if(don is None):
            raise ValueError("Khong tim thay don thuoc")
        if(don.trangthai != "ChoPhat"):
            raise ValueError("Chi huy duoc don thuoc chua phat")
        don.CapNhatTrangThai("DaHuy")
        self.donthuocrepo.Update(don)

    def LayDanhSachDonThuoc(self):
        return self.donthuocrepo.FindAll()


class HoaDonService():
    def __init__(self, hoadonrepo: HoaDonRepository, donthuocrepo: DonThuocRepository, thuocrepo: ThuocRepository, phieukhamreader: PhieuKhamReader):
        self.hoadonrepo = hoadonrepo
        self.donthuocrepo = donthuocrepo
        self.thuocrepo = thuocrepo
        self.phieukhamreader = phieukhamreader

    def TaoHoaDon(self, mahoadon, maphieukham, ngaylap):
        phieu = self.phieukhamreader.TimPhieuKham(maphieukham)
        if(phieu is None):
            raise ValueError("Ma phieu kham khong ton tai")
        if(phieu["TrangThai"] == "DaHuy"):
            raise ValueError("Phieu kham da huy, khong lap hoa don duoc")
        for hdcu in self.hoadonrepo.FindAll():
            if(hdcu.maphieukham == maphieukham):
                raise ValueError("Phieu kham nay da co hoa don")
        mabenhnhan = phieu["MaBenhNhan"]
        hd = HoaDon(mahoadon, maphieukham, mabenhnhan, ngaylap, "ChuaThanhToan")
        self.hoadonrepo.Save(hd)
        return hd

    def ThemChiPhiKham(self, mahoadon, machitiet, tenkhoanphi, dongia):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai != "ChuaThanhToan"):
            raise ValueError("Hoa don da thanh toan, khong the sua")
        for ct in hd.danhsachchitiet:
            if(ct.machitiet == machitiet):
                raise ValueError("Ma chi tiet hoa don bi trung")
        ct = ChiTietHoaDon(machitiet, mahoadon, "KHAM", hd.maphieukham, tenkhoanphi, 1, dongia)
        hd.ThemKhoanPhi(ct)
        self.hoadonrepo.Update(hd)

    def ThemChiPhiDichVu(self, mahoadon, machitiet, madoituong, tenkhoanphi, soluong, dongia):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai != "ChuaThanhToan"):
            raise ValueError("Hoa don da thanh toan, khong the sua")
        for ct in hd.danhsachchitiet:
            if(ct.machitiet == machitiet):
                raise ValueError("Ma chi tiet hoa don bi trung")
        ct = ChiTietHoaDon(machitiet, mahoadon, "DICH_VU", madoituong, tenkhoanphi, soluong, dongia)
        hd.ThemKhoanPhi(ct)
        self.hoadonrepo.Update(hd)

    def ThemChiPhiThuoc(self, mahoadon, madon):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai != "ChuaThanhToan"):
            raise ValueError("Hoa don da thanh toan, khong the sua")
        don = self.donthuocrepo.FindById(madon)
        if(don is None):
            raise ValueError("Khong tim thay don thuoc")
        if(don.trangthai != "DaPhat"):
            raise ValueError("Chi tinh tien don thuoc da phat")
        if(don.maphieukham != hd.maphieukham):
            raise ValueError("Don thuoc khong thuoc phieu kham cua hoa don nay")
        for ctcu in hd.danhsachchitiet:
            if(ctcu.loaiphi == "THUOC"):
                raise ValueError("Hoa don nay da tinh tien thuoc roi")
        dsmoi = []
        for ct in don.danhsachchitiet:
            thuoc = self.thuocrepo.FindById(ct.mathuoc)
            if(thuoc is None):
                raise ValueError(f"Thuoc {ct.mathuoc} khong con trong danh muc")
            macthd = f"CT_{mahoadon}_{ct.mathuoc}"
            cthd = ChiTietHoaDon(macthd, mahoadon, "THUOC", ct.mathuoc, thuoc.tenthuoc, ct.soluong, thuoc.TinhGiaBan())
            dsmoi.append(cthd)
        for cthd in dsmoi:
            hd.ThemKhoanPhi(cthd)
        self.hoadonrepo.Update(hd)

    def XoaKhoanPhi(self, mahoadon, machitiet):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai != "ChuaThanhToan"):
            raise ValueError("Hoa don da thanh toan, khong the xoa")
        hd.XoaKhoanPhi(machitiet)
        self.hoadonrepo.Update(hd)

    def TimHoaDon(self, mahoadon):
        return self.hoadonrepo.FindById(mahoadon)

    def LayDanhSachHoaDon(self):
        return self.hoadonrepo.FindAll()


class ThanhToanService():
    def __init__(self, thanhtoanrepo: ThanhToanRepository, hoadonrepo: HoaDonRepository):
        self.thanhtoanrepo = thanhtoanrepo
        self.hoadonrepo = hoadonrepo

    def ThanhToanTienMat(self, mathanhtoan, mahoadon, sotiennhan):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai == "DaThanhToan"):
            raise ValueError("Hoa don nay da thanh toan roi")
        if(hd.tongtien <= 0):
            raise ValueError("Hoa don chua co khoan phi nao")
        thoigian = datetime.now().isoformat(timespec="seconds")
        gd = ThanhToanTienMat(mathanhtoan, mahoadon, thoigian, sotiennhan, hd.tongtien)
        if(gd.ThanhToan(hd.tongtien)):
            self.thanhtoanrepo.Save(gd)
            hd.CapNhatTrangThai("DaThanhToan")
            self.hoadonrepo.Update(hd)
            return gd
        raise ValueError("So tien khach dua khong du de thanh toan")

    def ThanhToanChuyenKhoan(self, mathanhtoan, mahoadon, mathamchieu, nganhang):
        hd = self.hoadonrepo.FindById(mahoadon)
        if(hd is None):
            raise ValueError("Khong tim thay hoa don")
        if(hd.trangthai == "DaThanhToan"):
            raise ValueError("Hoa don nay da thanh toan roi")
        if(hd.tongtien <= 0):
            raise ValueError("Hoa don chua co khoan phi nao")
        thoigian = datetime.now().isoformat(timespec="seconds")
        gd = ThanhToanChuyenKhoan(mathanhtoan, mahoadon, thoigian, hd.tongtien, mathamchieu, nganhang)
        if(gd.ThanhToan(hd.tongtien)):
            self.thanhtoanrepo.Save(gd)
            hd.CapNhatTrangThai("DaThanhToan")
            self.hoadonrepo.Update(hd)
            return gd
        raise ValueError("Thong tin chuyen khoan khong hop le")

    def LayDanhSachGiaoDich(self):
        return self.thanhtoanrepo.FindAll()


class ThongKeService():
    def __init__(self, hoadonrepo: HoaDonRepository, donthuocrepo: DonThuocRepository, thuocrepo: ThuocRepository):
        self.hoadonrepo = hoadonrepo
        self.donthuocrepo = donthuocrepo
        self.thuocrepo = thuocrepo

    def ThongKeDoanhThu(self):
        tongdoanhthu = Decimal("0")
        dathanhtoan = 0
        chuathanhtoan = 0
        for hd in self.hoadonrepo.FindAll():
            if(hd.trangthai == "DaThanhToan"):
                tongdoanhthu = tongdoanhthu + hd.tongtien
                dathanhtoan = dathanhtoan + 1
            else:
                chuathanhtoan = chuathanhtoan + 1
        return tongdoanhthu, dathanhtoan, chuathanhtoan

    def ThongKeLuotBanThuoc(self):
        ketqua = {}
        for don in self.donthuocrepo.FindAll():
            if(don.trangthai == "DaPhat"):
                for ct in don.danhsachchitiet:
                    if(ct.mathuoc in ketqua):
                        ketqua[ct.mathuoc] = ketqua[ct.mathuoc] + ct.soluong
                    else:
                        ketqua[ct.mathuoc] = ct.soluong
        return ketqua

    def ThongKeTonKho(self):
        return self.thuocrepo.FindAll()

    def ThongKeThuocSapHetHang(self, nguong=10):
        danhsach = []
        for thuoc in self.thuocrepo.FindAll():
            if(thuoc.soluongton < nguong):
                danhsach.append(thuoc)
        return danhsach

    def ThongKeThuocDaHetHan(self):
        danhsach = []
        for thuoc in self.thuocrepo.FindAll():
            if(thuoc.KiemTraHetHan()):
                danhsach.append(thuoc)
        return danhsach

    def ThongKeThuocSapHetHan(self, songay=30):
        danhsach = []
        homnay = date.today()
        for thuoc in self.thuocrepo.FindAll():
            songayconlai = (thuoc.hansudung - homnay).days
            if(songayconlai >= 0 and songayconlai <= songay):
                danhsach.append(thuoc)
        return danhsach