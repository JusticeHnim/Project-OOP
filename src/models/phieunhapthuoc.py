from decimal import Decimal
class PhieuNhapThuoc():
    def __init__(self,maphieunhap,mathuoc,soluongnhap,dongianhap,ngaynhap,nhacungcap):
        if(soluongnhap<=0):
            raise ValueError("So luong nhap phai lon hon 0")
        dongia=Decimal(str(dongianhap))
        if(dongia<0):
            raise ValueError("Don gia nhap khong duoc am")
        self.maphieunhap=maphieunhap
        self.mathuoc=mathuoc
        self.soluongnhap=soluongnhap
        self.dongianhap=dongia
        self.ngaynhap=ngaynhap
        self.nhacungcap=nhacungcap
    def TinhTongTien(self):
        return self.dongianhap*Decimal(str(self.soluongnhap))
    def __str__(self):
        return f"Ma phieu nhap : {self.maphieunhap} - Ma thuoc : {self.mathuoc} - So luong : {self.soluongnhap} - Don gia : {self.dongianhap} - Ngay nhap : {self.ngaynhap} - NCC : {self.nhacungcap}"