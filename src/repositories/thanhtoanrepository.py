from src.models.giaodich import GiaoDichThanhToan
from src.utils.csvhelper import CsvHelper

class ThanhToanRepository():
    def __init__(self):
        self.tenfile="ThanhToan.csv"
        self.tieude=["MaThanhToan","MaHoaDon","PhuongThuc","SoTien","NgayThanhToan","TrangThai","MaThamChieu","NganHang"]
        self.danhsach=[]
        self.DocTuFile()

    def DocTuFile(self):
        cacdong=CsvHelper.DocCsv(self.tenfile)
        self.danhsach=[]
        for dong in cacdong:
            gd=GiaoDichThanhToan(dong["MaThanhToan"],dong["MaHoaDon"],dong["PhuongThuc"],dong["SoTien"],dong["NgayThanhToan"],dong["TrangThai"],dong["MaThamChieu"],dong["NganHang"])
            self.danhsach.append(gd)

    def FindAll(self):
        return self.danhsach

    def FindById(self,mathanhtoan):
        for gd in self.danhsach:
            if(gd.mathanhtoan==mathanhtoan):
                return gd
        return None

    def Save(self,gd:GiaoDichThanhToan):
        if(self.FindById(gd.mathanhtoan) is not None):
            raise ValueError("Ma thanh toan da ton tai")
        self.danhsach.append(gd)
        self.SaveAll()

    def SaveAll(self):
        danhsachdong=[]
        for gd in self.danhsach:
            dong={
                "MaThanhToan":gd.mathanhtoan,
                "MaHoaDon":gd.mahoadon,
                "PhuongThuc":gd.phuongthuc,
                "SoTien":str(gd.sotien),
                "NgayThanhToan":str(gd.ngaythanhtoan),
                "TrangThai":gd.trangthai,
                "MaThamChieu":gd.mathamchieu,
                "NganHang":gd.nganhang
            }
            danhsachdong.append(dong)
        CsvHelper.GhiCsv(self.tenfile,self.tieude,danhsachdong)