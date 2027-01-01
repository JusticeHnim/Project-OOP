from decimal import Decimal
from src.interfaces.thanhtoan import ThanhToan

class GiaoDichThanhToan():
    def __init__(self,mathanhtoan,mahoadon,phuongthuc,sotien,ngaythanhtoan,trangthai,mathamchieu="",nganhang=""):
        self.mathanhtoan=mathanhtoan
        self.mahoadon=mahoadon
        self.phuongthuc=phuongthuc
        self.sotien=sotien
        self.ngaythanhtoan=ngaythanhtoan
        self.trangthai=trangthai
        self.mathamchieu=mathamchieu
        self.nganhang=nganhang

    @property
    def sotien(self):
        return self._sotien

    @sotien.setter
    def sotien(self,value):
        tien=Decimal(str(value))
        if(tien<0):
            raise ValueError("So tien khong duoc am")
        self._sotien=tien

    @property
    def trangthai(self):
        return self._trangthai

    @trangthai.setter
    def trangthai(self,value):
        if(value not in ["ChuaThanhToan","DaThanhToan","ThatBai"]):
            raise ValueError("Trang thai thanh toan khong hop le")
        self._trangthai=value

    def __str__(self):
        return f"Ma TT : {self.mathanhtoan} - Ma HD : {self.mahoadon} - Phuong thuc : {self.phuongthuc} - So tien : {self.sotien} - Trang thai : {self.trangthai}"

class ThanhToanTienMat(GiaoDichThanhToan,ThanhToan):
    def __init__(self,mathanhtoan,mahoadon,ngaythanhtoan,sotiennhan,tonghoadon):
        super().__init__(mathanhtoan,mahoadon,"TienMat",tonghoadon,ngaythanhtoan,"ChuaThanhToan")
        self.sotiennhan=sotiennhan
        self.tienthua=Decimal("0")

    @property
    def sotiennhan(self):
        return self._sotiennhan

    @sotiennhan.setter
    def sotiennhan(self,value):
        tien=Decimal(str(value))
        if(tien<0):
            raise ValueError("So tien nhan khong duoc am")
        self._sotiennhan=tien

    def TinhTienThua(self,tonghoadon):
        tong=Decimal(str(tonghoadon))
        return self.sotiennhan-tong

    def ThanhToan(self,sotien:Decimal):
        tong=Decimal(str(sotien))
        if(self.sotiennhan>=tong and tong>0):
            self.tienthua=self.TinhTienThua(tong)
            self.sotien=tong
            self.trangthai="DaThanhToan"
            return True
        return False

    def __str__(self):
        return f"{super().__str__()} - Khach dua : {self.sotiennhan} - Tien thua : {self.tienthua}"

class ThanhToanChuyenKhoan(GiaoDichThanhToan,ThanhToan):
    def __init__(self,mathanhtoan,mahoadon,ngaythanhtoan,tonghoadon,mathamchieu,nganhang):
        super().__init__(mathanhtoan,mahoadon,"ChuyenKhoan",tonghoadon,ngaythanhtoan,"ChuaThanhToan",mathamchieu,nganhang)

    def ThanhToan(self,sotien:Decimal):
        tong=Decimal(str(sotien))
        if(self.mathamchieu and self.nganhang and tong>0):
            self.sotien=tong
            self.trangthai="DaThanhToan"
            return True
        return False

    def __str__(self):
        return f"{super().__str__()} - Ma tham chieu : {self.mathamchieu} - Ngan hang : {self.nganhang}"