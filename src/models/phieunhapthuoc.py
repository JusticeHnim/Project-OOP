from decimal import Decimal

class PhieuNhapThuoc():
    def __init__(self,maphieunhap,mathuoc,soluongnhap,dongianhap,ngaynhap,nhacungcap):
        self.maphieunhap=maphieunhap
        self.mathuoc=mathuoc
        self.soluongnhap=soluongnhap
        self.dongianhap=dongianhap
        self.ngaynhap=ngaynhap
        self.nhacungcap=nhacungcap

    @property
    def soluongnhap(self):
        return self._soluongnhap

    @soluongnhap.setter
    def soluongnhap(self,value):
        if(int(value)<=0):
            raise ValueError("So luong nhap phai lon hon 0")
        self._soluongnhap=int(value)

    @property
    def dongianhap(self):
        return self._dongianhap

    @dongianhap.setter
    def dongianhap(self,value):
        dongia=Decimal(str(value))
        if(dongia<0):
            raise ValueError("Don gia nhap khong duoc am")
        self._dongianhap=dongia

    def TaoPhieuNhap(self):
        if(not self.mathuoc):
            return False
        if(not self.ngaynhap):
            return False
        return True

    def TinhTongTien(self):
        return self.dongianhap*Decimal(str(self.soluongnhap))

    def __str__(self):
        return f"Ma phieu nhap : {self.maphieunhap} - Ma thuoc : {self.mathuoc} - So luong : {self.soluongnhap} - Don gia : {self.dongianhap} - Ngay nhap : {self.ngaynhap} - NCC : {self.nhacungcap}"