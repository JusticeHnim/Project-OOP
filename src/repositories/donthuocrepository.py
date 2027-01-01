from src.models.donthuoc import DonThuoc,ChiTietDonThuoc
from src.utils.csvhelper import CsvHelper

class DonThuocRepository():
    def __init__(self):
        self.filedon="DonThuoc.csv"
        self.filechitiet="ChiTietDonThuoc.csv"
        self.tieudedon=["MaDon","MaPhieuKham","NgayKe","MaBacSi","TrangThai"]
        self.tieudechitiet=["MaChiTiet","MaDon","MaThuoc","SoLuong","LieuDung","SoLanMoiNgay","SoNgayDung","GhiChu"]
        self.danhsach=[]
        self.DocTuFile()

    def DocTuFile(self):
        cacdongdon=CsvHelper.DocCsv(self.filedon)
        cacdongct=CsvHelper.DocCsv(self.filechitiet)
        self.danhsach=[]
        for dong in cacdongdon:
            don=DonThuoc(dong["MaDon"],dong["MaPhieuKham"],dong["NgayKe"],dong["MaBacSi"],dong["TrangThai"])
            self.danhsach.append(don)
        for dong in cacdongct:
            ct=ChiTietDonThuoc(dong["MaChiTiet"],dong["MaDon"],dong["MaThuoc"],dong["SoLuong"],dong["LieuDung"],dong["SoLanMoiNgay"],dong["SoNgayDung"],dong["GhiChu"])
            don=self.FindById(ct.madon)
            if(don is not None):
                don.danhsachchitiet.append(ct)

    def FindAll(self):
        return self.danhsach

    def FindById(self,madon):
        for don in self.danhsach:
            if(don.madon==madon):
                return don
        return None

    def Save(self,don:DonThuoc):
        if(self.FindById(don.madon) is not None):
            raise ValueError("Ma don thuoc da ton tai")
        self.danhsach.append(don)
        self.SaveAll()

    def Update(self,donmoi:DonThuoc):
        for i in range(len(self.danhsach)):
            if(self.danhsach[i].madon==donmoi.madon):
                self.danhsach[i]=donmoi
                self.SaveAll()
                return
        raise ValueError("Khong tim thay don thuoc de cap nhat")

    def SaveAll(self):
        danhsachdongdon=[]
        danhsachdongct=[]
        for don in self.danhsach:
            dongdon={
                "MaDon":don.madon,
                "MaPhieuKham":don.maphieukham,
                "NgayKe":str(don.ngayke),
                "MaBacSi":don.mabacsi,
                "TrangThai":don.trangthai
            }
            danhsachdongdon.append(dongdon)
            for ct in don.danhsachchitiet:
                dongct={
                    "MaChiTiet":ct.machitiet,
                    "MaDon":ct.madon,
                    "MaThuoc":ct.mathuoc,
                    "SoLuong":str(ct.soluong),
                    "LieuDung":ct.lieudung,
                    "SoLanMoiNgay":str(ct.solanmoingay),
                    "SoNgayDung":str(ct.songaydung),
                    "GhiChu":ct.ghichu
                }
                danhsachdongct.append(dongct)
        CsvHelper.GhiCsv(self.filedon,self.tieudedon,danhsachdongdon)
        CsvHelper.GhiCsv(self.filechitiet,self.tieudechitiet,danhsachdongct)