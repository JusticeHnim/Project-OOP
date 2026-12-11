from src.utils.csvhelper import CsvHelper

class PhieuKhamReader():
    def LayTatCaPhieuKham(self):
        return CsvHelper.DocCsv("PhieuKham.csv")

    def TimPhieuKham(self,maphieu):
        danhsach=CsvHelper.DocCsv("PhieuKham.csv")
        for dong in danhsach:
            if(dong["MaPhieu"]==maphieu):
                return dong
        return None

    def KiemTraBenhNhanTonTai(self,mabn):
        danhsach=CsvHelper.DocCsv("BenhNhan.csv")
        for dong in danhsach:
            if(dong["MaBN"]==mabn):
                return True
        return False

    def KiemTraBacSiTonTai(self,manv):
        danhsach=CsvHelper.DocCsv("NhanVien.csv")
        for dong in danhsach:
            if(dong["MaNV"]==manv and dong["LoaiNhanVien"]=="BACSI"):
                return True
        return False