from src.models.phieunhapthuoc import PhieuNhapThuoc
from src.utils.csvhelper import CsvHelper

class PhieuNhapRepository():
    def __init__(self):
        self.tenfile="PhieuNhapThuoc.csv"
        self.tieude=["MaPhieuNhap","MaThuoc","SoLuongNhap","DonGiaNhap","NgayNhap","NhaCungCap"]
        self.danhsach=[]
        self.DocTuFile()

    def DocTuFile(self):
        cacdong=CsvHelper.DocCsv(self.tenfile)
        self.danhsach=[]
        for dong in cacdong:
            phieu=PhieuNhapThuoc(dong["MaPhieuNhap"],dong["MaThuoc"],dong["SoLuongNhap"],dong["DonGiaNhap"],dong["NgayNhap"],dong["NhaCungCap"])
            self.danhsach.append(phieu)

    def FindAll(self):
        return self.danhsach

    def FindById(self,maphieunhap):
        for phieu in self.danhsach:
            if(phieu.maphieunhap==maphieunhap):
                return phieu
        return None

    def Save(self,phieu:PhieuNhapThuoc):
        if(self.FindById(phieu.maphieunhap) is not None):
            raise ValueError("Ma phieu nhap da ton tai")
        self.danhsach.append(phieu)
        self.SaveAll()

    def SaveAll(self):
        danhsachdong=[]
        for phieu in self.danhsach:
            dong={
                "MaPhieuNhap":phieu.maphieunhap,
                "MaThuoc":phieu.mathuoc,
                "SoLuongNhap":str(phieu.soluongnhap),
                "DonGiaNhap":str(phieu.dongianhap),
                "NgayNhap":str(phieu.ngaynhap),
                "NhaCungCap":phieu.nhacungcap
            }
            danhsachdong.append(dong)
        CsvHelper.GhiCsv(self.tenfile,self.tieude,danhsachdong)