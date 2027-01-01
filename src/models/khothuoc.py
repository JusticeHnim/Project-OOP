class KhoThuoc():
    def __init__(self,makho,tenkho,vitri,danhsachthuoc=None):
        self.makho=makho
        self.tenkho=tenkho
        self.vitri=vitri
        self.danhsachthuoc=danhsachthuoc

    @property
    def tenkho(self):
        return self._tenkho

    @tenkho.setter
    def tenkho(self,value):
        if(not value):
            raise ValueError("Ten kho khong duoc rong")
        self._tenkho=value

    @property
    def danhsachthuoc(self):
        return self._danhsachthuoc

    @danhsachthuoc.setter
    def danhsachthuoc(self,value):
        if value is None:
            self._danhsachthuoc=[]
        else:
            self._danhsachthuoc=value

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