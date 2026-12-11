class KhoThuoc():
    def __init__(self,makho,tenkho,vitri,danhsachthuoc=None):
        self.makho=makho
        self.tenkho=tenkho
        self.vitri=vitri
        if danhsachthuoc is None:
            self.danhsachthuoc=[]
        else:
            self.danhsachthuoc=danhsachthuoc

    def ThemThuoc(self,thuoc):
        if(self.TimThuoc(thuoc.mathuoc) is not None):
            raise ValueError("Ma thuoc da ton tai trong kho")
        self.danhsachthuoc.append(thuoc)

    def XoaThuoc(self,mathuoc):
        thuoc=self.TimThuoc(mathuoc)
        if(thuoc is not None):
            self.danhsachthuoc.remove(thuoc)

    def TimThuoc(self,mathuoc):
        for thuoc in self.danhsachthuoc:
            if(thuoc.mathuoc==mathuoc):
                return thuoc
        return None

    def KiemTraTonKho(self,mathuoc,soluong):
        thuoc=self.TimThuoc(mathuoc)
        if(thuoc is None):
            return False
        return thuoc.KiemTraSoLuongTon(soluong)

    def LayThuocSapHet(self,nguong=10):
        danhsachsaphet=[]
        for thuoc in self.danhsachthuoc:
            if(thuoc.soluongton<nguong):
                danhsachsaphet.append(thuoc)
        return danhsachsaphet

    def LayThuocHetHan(self):
        danhsachhethan=[]
        for thuoc in self.danhsachthuoc:
            if(thuoc.KiemTraHetHan()):
                danhsachhethan.append(thuoc)
        return danhsachhethan

    def __str__(self):
        return f"Ma kho : {self.makho} - Ten kho : {self.tenkho} - Vi tri : {self.vitri} - So loai thuoc : {len(self.danhsachthuoc)}"