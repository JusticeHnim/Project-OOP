from src.models.thuoc import Thuoc,ThuocVien,ThuocNuoc,ThuocTiem
from src.utils.csvhelper import CsvHelper

class ThuocRepository():
    def __init__(self):
        self.tenfile="Thuoc.csv"
        self.tieude=["MaThuoc","LoaiThuoc","TenThuoc","DonVi","DonGia","SoLuongTon","MoTa","HanSuDung","NhaSanXuat",
                     "HamLuong","SoVienMoiVi","DungTich","DonViDungTich","TheTich","NongDo"]
        self.danhsach=[]
        self.DocTuFile()

    def DocTuFile(self):
        cacdong=CsvHelper.DocCsv(self.tenfile)
        self.danhsach=[]
        for dong in cacdong:
            loaithuoc=dong["LoaiThuoc"]
            chung=[dong["MaThuoc"],dong["TenThuoc"],dong["DonVi"],dong["DonGia"],dong["SoLuongTon"],dong["MoTa"],dong["HanSuDung"],dong["NhaSanXuat"]]
            if(loaithuoc=="THUOCVIEN"):
                thuoc=ThuocVien(*chung,dong.get("HamLuong") or "",dong.get("SoVienMoiVi") or 0)
            elif(loaithuoc=="THUOCNUOC"):
                thuoc=ThuocNuoc(*chung,dong.get("DungTich") or 1,dong.get("DonViDungTich") or "")
            elif(loaithuoc=="THUOCTIEM"):
                thuoc=ThuocTiem(*chung,dong.get("TheTich") or 1,dong.get("NongDo") or "")
            else:
                raise ValueError(f"Loai thuoc khong hop le: {loaithuoc}")
            self.danhsach.append(thuoc)

    def FindAll(self):
        return self.danhsach

    def FindById(self,mathuoc):
        for thuoc in self.danhsach:
            if(thuoc.mathuoc==mathuoc):
                return thuoc
        return None

    def Save(self,thuoc:Thuoc):
        if(self.FindById(thuoc.mathuoc) is not None):
            raise ValueError("Ma thuoc da ton tai")
        self.danhsach.append(thuoc)
        self.SaveAll()

    def Update(self,thuocmoi:Thuoc):
        for i in range(len(self.danhsach)):
            if(self.danhsach[i].mathuoc==thuocmoi.mathuoc):
                self.danhsach[i]=thuocmoi
                self.SaveAll()
                return
        raise ValueError("Khong tim thay thuoc de cap nhat")

    def Delete(self,mathuoc):
        thuoc=self.FindById(mathuoc)
        if(thuoc is None):
            raise ValueError("Khong tim thay thuoc de xoa")
        self.danhsach.remove(thuoc)
        self.SaveAll()

    def SaveAll(self):
        danhsachdong=[]
        for thuoc in self.danhsach:
            dong={
                "MaThuoc":thuoc.mathuoc,
                "TenThuoc":thuoc.tenthuoc,
                "DonVi":thuoc.donvi,
                "DonGia":str(thuoc.dongia),
                "SoLuongTon":str(thuoc.soluongton),
                "MoTa":thuoc.mota,
                "HanSuDung":thuoc.hansudung.isoformat(),
                "NhaSanXuat":thuoc.nhasanxuat
            }
            if isinstance(thuoc,ThuocVien):
                dong["LoaiThuoc"]="THUOCVIEN"
                dong["HamLuong"]=thuoc.hamluong
                dong["SoVienMoiVi"]=thuoc.sovienmoivi
            elif isinstance(thuoc,ThuocNuoc):
                dong["LoaiThuoc"]="THUOCNUOC"
                dong["DungTich"]=str(thuoc.dungtich)
                dong["DonViDungTich"]=thuoc.donvidungtich
            elif isinstance(thuoc,ThuocTiem):
                dong["LoaiThuoc"]="THUOCTIEM"
                dong["TheTich"]=str(thuoc.thetich)
                dong["NongDo"]=thuoc.nongdo
            else:
                raise TypeError("Doi tuong khong thuoc lop Thuoc")
            danhsachdong.append(dong)
        CsvHelper.GhiCsv(self.tenfile,self.tieude,danhsachdong)