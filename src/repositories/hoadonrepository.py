from src.models.hoadon import HoaDon,ChiTietHoaDon
from src.utils.csvhelper import CsvHelper

class HoaDonRepository():
    def __init__(self):
        self.filehoadon="HoaDon.csv"
        self.filechitiet="ChiTietHoaDon.csv"
        self.tieudehoadon=["MaHoaDon","MaPhieuKham","MaBenhNhan","NgayLap","TongTien","TrangThai"]
        self.tieudechitiet=["MaChiTiet","MaHoaDon","LoaiPhi","MaDoiTuong","TenKhoanPhi","SoLuong","DonGia","ThanhTien"]
        self.danhsach=[]
        self.DocTuFile()

    def DocTuFile(self):
        cacdonghd=CsvHelper.DocCsv(self.filehoadon)
        cacdongct=CsvHelper.DocCsv(self.filechitiet)
        self.danhsach=[]
        for dong in cacdonghd:
            hd=HoaDon(dong["MaHoaDon"],dong["MaPhieuKham"],dong["MaBenhNhan"],dong["NgayLap"],dong["TrangThai"])
            self.danhsach.append(hd)
        for dong in cacdongct:
            ct=ChiTietHoaDon(dong["MaChiTiet"],dong["MaHoaDon"],dong["LoaiPhi"],dong["MaDoiTuong"],dong["TenKhoanPhi"],dong["SoLuong"],dong["DonGia"])
            hd=self.FindById(ct.mahoadon)
            if(hd is not None):
                hd.ThemKhoanPhi(ct)

    def FindAll(self):
        return self.danhsach

    def FindById(self,mahoadon):
        for hd in self.danhsach:
            if(hd.mahoadon==mahoadon):
                return hd
        return None

    def Save(self,hd:HoaDon):
        if(self.FindById(hd.mahoadon) is not None):
            raise ValueError("Ma hoa don da ton tai")
        self.danhsach.append(hd)
        self.SaveAll()

    def Update(self,hdmoi:HoaDon):
        for i in range(len(self.danhsach)):
            if(self.danhsach[i].mahoadon==hdmoi.mahoadon):
                self.danhsach[i]=hdmoi
                self.SaveAll()
                return
        raise ValueError("Khong tim thay hoa don de cap nhat")

    def SaveAll(self):
        danhsachdonghd=[]
        danhsachdongct=[]
        for hd in self.danhsach:
            hd.TinhTongTien()
            donghd={
                "MaHoaDon":hd.mahoadon,
                "MaPhieuKham":hd.maphieukham,
                "MaBenhNhan":hd.mabenhnhan,
                "NgayLap":str(hd.ngaylap),
                "TongTien":str(hd.tongtien),
                "TrangThai":hd.trangthai
            }
            danhsachdonghd.append(donghd)
            for ct in hd.danhsachchitiet:
                dongct={
                    "MaChiTiet":ct.machitiet,
                    "MaHoaDon":ct.mahoadon,
                    "LoaiPhi":ct.loaiphi,
                    "MaDoiTuong":ct.madoituong,
                    "TenKhoanPhi":ct.tenkhoanphi,
                    "SoLuong":str(ct.soluong),
                    "DonGia":str(ct.dongia),
                    "ThanhTien":str(ct.thanhtien)
                }
                danhsachdongct.append(dongct)
        CsvHelper.GhiCsv(self.filehoadon,self.tieudehoadon,danhsachdonghd)
        CsvHelper.GhiCsv(self.filechitiet,self.tieudechitiet,danhsachdongct)