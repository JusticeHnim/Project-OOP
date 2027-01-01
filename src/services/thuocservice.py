from src.models.thuoc import Thuoc
from src.models.phieunhapthuoc import PhieuNhapThuoc
from src.repositories.thuocrepository import ThuocRepository
from src.repositories.phieunhaprepository import PhieuNhapRepository
from src.repositories.donthuocrepository import DonThuocRepository


class ThuocService():
    def __init__(self, thuocrepo: ThuocRepository, donthuocrepo: DonThuocRepository):
        self.thuocrepo = thuocrepo
        self.donthuocrepo = donthuocrepo

    def ThemThuoc(self, thuoc: Thuoc):
        if(self.thuocrepo.FindById(thuoc.mathuoc) is not None):
            raise ValueError("Ma thuoc da ton tai")
        self.thuocrepo.Save(thuoc)

    def SuaThuoc(self, thuocmoi: Thuoc):
        if(self.thuocrepo.FindById(thuocmoi.mathuoc) is None):
            raise ValueError("Khong tim thay thuoc de sua")
        self.thuocrepo.Update(thuocmoi)

    def XoaThuoc(self, mathuoc):
        thuoc = self.thuocrepo.FindById(mathuoc)
        if(thuoc is None):
            raise ValueError("Khong tim thay thuoc de xoa")
        for don in self.donthuocrepo.FindAll():
            for ct in don.danhsachchitiet:
                if(ct.mathuoc == mathuoc):
                    raise ValueError("Thuoc da nam trong don thuoc, khong the xoa")
        self.thuocrepo.Delete(mathuoc)

    def TimThuoc(self, mathuoc):
        return self.thuocrepo.FindById(mathuoc)

    def LayDanhSachThuoc(self):
        return self.thuocrepo.FindAll()


class KhoThuocService():
    def __init__(self, thuocrepo: ThuocRepository, phieunhaprepo: PhieuNhapRepository):
        self.thuocrepo = thuocrepo
        self.phieunhaprepo = phieunhaprepo

    def NhapThuoc(self, phieunhap: PhieuNhapThuoc):
        thuoc = self.thuocrepo.FindById(phieunhap.mathuoc)
        if(thuoc is None):
            raise ValueError("Ma thuoc khong ton tai")
        if(not phieunhap.TaoPhieuNhap()):
            raise ValueError("Thong tin phieu nhap khong hop le")
        thuoc.soluongton = thuoc.soluongton + phieunhap.soluongnhap
        self.thuocrepo.Update(thuoc)
        self.phieunhaprepo.Save(phieunhap)

    def LayDanhSachPhieuNhap(self):
        return self.phieunhaprepo.FindAll()

    def KiemTraTonKho(self, mathuoc, soluongcan):
        thuoc = self.thuocrepo.FindById(mathuoc)
        if(thuoc is None):
            raise ValueError("Ma thuoc khong ton tai")
        return thuoc.KiemTraSoLuongTon(soluongcan)

    def KiemTraThuocHetHan(self):
        danhsach = []
        for thuoc in self.thuocrepo.FindAll():
            if(thuoc.KiemTraHetHan()):
                danhsach.append(thuoc)
        return danhsach

    def LayDanhSachThuocSapHet(self, nguong=10):
        danhsach = []
        for thuoc in self.thuocrepo.FindAll():
            if(thuoc.soluongton < nguong):
                danhsach.append(thuoc)
        return danhsach