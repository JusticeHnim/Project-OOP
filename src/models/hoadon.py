from decimal import Decimal

class ChiTietHoaDon():
    def __init__(self,machitiet,mahoadon,loaiphi,madoituong,tenkhoanphi,soluong,dongia):
        self.machitiet=machitiet
        self.mahoadon=mahoadon
        self.loaiphi=loaiphi
        self.madoituong=madoituong
        self.tenkhoanphi=tenkhoanphi
        self.soluong=soluong
        self.dongia=dongia
        self.thanhtien=self.TinhThanhTien()

    @property
    def loaiphi(self):
        return self._loaiphi

    @loaiphi.setter
    def loaiphi(self,value):
        danhsachloaiphi=["KHAM","DICH_VU","THUOC"]
        if(value not in danhsachloaiphi):
            raise ValueError("Loai phi phai la KHAM, DICH_VU hoac THUOC")
        self._loaiphi=value

    @property
    def soluong(self):
        return self._soluong

    @soluong.setter
    def soluong(self,value):
        sl=int(value)
        if(sl<=0):
            raise ValueError("So luong phai lon hon 0 va don gia khong duoc am")
        self._soluong=sl

    @property
    def dongia(self):
        return self._dongia

    @dongia.setter
    def dongia(self,value):
        gia=Decimal(str(value))
        if(gia<0):
            raise ValueError("So luong phai lon hon 0 va don gia khong duoc am")
        self._dongia=gia

    def TinhThanhTien(self):
        self.thanhtien=Decimal(str(self.soluong))*self.dongia
        return self.thanhtien

    def __str__(self):
        return f"[{self.loaiphi}] {self.tenkhoanphi} - SL : {self.soluong} - Don gia : {self.dongia} - Thanh tien : {self.thanhtien}"

class HoaDon():
    def __init__(self,mahoadon,maphieukham,mabenhnhan,ngaylap,trangthai="ChuaThanhToan",danhsachchitiet=None):
        self.mahoadon=mahoadon
        self.maphieukham=maphieukham
        self.mabenhnhan=mabenhnhan
        self.ngaylap=ngaylap
        self.trangthai=trangthai
        if danhsachchitiet is None:
            self.danhsachchitiet=[]
        else:
            self.danhsachchitiet=danhsachchitiet
        self.tongtien=self.TinhTongTien()

    @property
    def trangthai(self):
        return self._trangthai

    @trangthai.setter
    def trangthai(self,value):
        if(value not in ["ChuaThanhToan","DaThanhToan"]):
            raise ValueError("Trang thai hoa don khong hop le")
        self._trangthai=value

    def ThemKhoanPhi(self,chitiet:ChiTietHoaDon):
        if not isinstance(chitiet,ChiTietHoaDon):
            raise TypeError("Khong thuoc Chi Tiet Hoa Don")
        self.danhsachchitiet.append(chitiet)
        self.TinhTongTien()

    def XoaKhoanPhi(self,machitiet):
        for ct in self.danhsachchitiet:
            if(ct.machitiet==machitiet):
                self.danhsachchitiet.remove(ct)
                self.TinhTongTien()
                return

    def TinhTongTien(self):
        tong=Decimal("0")
        for ct in self.danhsachchitiet:
            tong=tong+ct.TinhThanhTien()
        self.tongtien=tong
        return self.tongtien

    def CapNhatTrangThai(self,trangthaimoi):
        self.trangthai=trangthaimoi

    def HienThiHoaDon(self):
        print(f"=== HOA DON {self.mahoadon} ===")
        print(f"Ma phieu kham : {self.maphieukham} | Ma benh nhan : {self.mabenhnhan} | Ngay lap : {self.ngaylap}")
        for ct in self.danhsachchitiet:
            print("  -",ct)
        print(f"Tong tien : {self.tongtien} | Trang thai : {self.trangthai}")

    def __str__(self):
        return f"Ma HD : {self.mahoadon} - Ma PK : {self.maphieukham} - Ma BN : {self.mabenhnhan} - Ngay : {self.ngaylap} - Tong : {self.tongtien} - Trang thai : {self.trangthai}"