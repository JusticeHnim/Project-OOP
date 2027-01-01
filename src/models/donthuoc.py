from decimal import Decimal

class ChiTietDonThuoc():
    def __init__(self,machitiet,madon,mathuoc,soluong,lieudung,solanmoingay,songaydung,ghichu=""):
        self.machitiet=machitiet
        self.madon=madon
        self.mathuoc=mathuoc
        self.soluong=soluong
        self.lieudung=lieudung
        self.solanmoingay=solanmoingay
        self.songaydung=songaydung
        self.ghichu=ghichu

    @property
    def soluong(self):
        return self._soluong

    @soluong.setter
    def soluong(self,value):
        self._soluong=int(value)

    @property
    def solanmoingay(self):
        return self._solanmoingay

    @solanmoingay.setter
    def solanmoingay(self,value):
        self._solanmoingay=int(value)

    @property
    def songaydung(self):
        return self._songaydung

    @songaydung.setter
    def songaydung(self,value):
        self._songaydung=int(value)

    def KiemTraHopLe(self):
        if(not self.machitiet or not self.mathuoc):
            return False
        if(self.soluong<=0 or self.solanmoingay<=0 or self.songaydung<=0):
            return False
        return True

    def TinhThanhTien(self,dongia):
        return Decimal(str(self.soluong))*Decimal(str(dongia))

    def __str__(self):
        return f"Ma CT : {self.machitiet} - Ma thuoc : {self.mathuoc} - SL : {self.soluong} - Lieu : {self.lieudung} ({self.solanmoingay} lan/ngay x {self.songaydung} ngay)"

class DonThuoc():
    def __init__(self,madon,maphieukham,ngayke,mabacsi,trangthai="ChoPhat",danhsachchitiet=None):
        self.madon=madon
        self.maphieukham=maphieukham
        self.ngayke=ngayke
        self.mabacsi=mabacsi
        self._trangthai=trangthai
        self.trangthai=trangthai
        if danhsachchitiet is None:
            self.danhsachchitiet=[]
        else:
            self.danhsachchitiet=danhsachchitiet

    @property
    def trangthai(self):
        return self._trangthai

    @trangthai.setter
    def trangthai(self,value):
        danhsachhople=["ChoPhat","DaPhat","DaHuy"]
        if(value not in danhsachhople):
            raise ValueError("Trang thai don thuoc khong hop le")
        if(hasattr(self,"_trangthai") and self._trangthai=="DaPhat" and value=="ChoPhat"):
            raise ValueError("Don da phat khong the quay lai ChoPhat")
        self._trangthai=value

    def ThemChiTiet(self,chitiet:ChiTietDonThuoc):
        if not isinstance(chitiet,ChiTietDonThuoc):
            raise TypeError("Khong thuoc Chi Tiet Don Thuoc")
        if not chitiet.KiemTraHopLe():
            raise ValueError("Chi tiet don thuoc khong hop le")
        for ct in self.danhsachchitiet:
            if(ct.mathuoc==chitiet.mathuoc):
                raise ValueError("Thuoc da ton tai trong don")
        self.danhsachchitiet.append(chitiet)

    def XoaChiTiet(self,machitiet):
        for ct in self.danhsachchitiet:
            if(ct.machitiet==machitiet):
                self.danhsachchitiet.remove(ct)
                return

    def CapNhatTrangThai(self,trangthaimoi):
        self.trangthai=trangthaimoi

    def __str__(self):
        return f"Ma don : {self.madon} - Ma PK : {self.maphieukham} - Ngay ke : {self.ngayke} - Ma BS : {self.mabacsi} - Trang thai : {self.trangthai}"