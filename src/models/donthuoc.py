from decimal import Decimal

class ChiTietDonThuoc():
    def __init__(self,machitiet,madon,mathuoc,soluong,lieudung,solanmoingay,songaydung,ghichu=""):
        self.machitiet=machitiet
        self.madon=madon
        self.mathuoc=mathuoc
        self.soluong=int(soluong)
        self.lieudung=lieudung
        self.solanmoingay=int(solanmoingay)
        self.songaydung=int(songaydung)
        self.ghichu=ghichu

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
        self.trangthai=trangthai
        if danhsachchitiet is None:
            self.danhsachchitiet=[]
        else:
            self.danhsachchitiet=danhsachchitiet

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
        danhsachhople=["ChoPhat","DaPhat","DaHuy"]
        if(trangthaimoi not in danhsachhople):
            raise ValueError("Trang thai don thuoc khong hop le")
        if(self.trangthai=="DaPhat" and trangthaimoi=="ChoPhat"):
            raise ValueError("Don da phat khong the quay lai ChoPhat")
        self.trangthai=trangthaimoi

    def __str__(self):
        return f"Ma don : {self.madon} - Ma PK : {self.maphieukham} - Ngay ke : {self.ngayke} - Ma BS : {self.mabacsi} - Trang thai : {self.trangthai}"