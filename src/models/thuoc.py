from abc import ABC , abstractmethod
from decimal import Decimal
from datetime import date
class Thuoc(ABC):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat):
        if(not mathuoc or not tenthuoc):
            raise ValueError("Ma thuoc va ten thuoc khong duoc rong")
        self.mathuoc=mathuoc
        self.tenthuoc=tenthuoc
        self.donvi=donvi
        self.dongia=Decimal(str(dongia))
        self.soluongton=int(soluongton)
        if(self.dongia<0 or self.soluongton<0):
            raise ValueError("Don gia va so luong ton khong duoc am")
        self.mota=mota
        if isinstance(hansudung,str):
            self.hansudung=date.fromisoformat(hansudung)
        else:
            self.hansudung=hansudung
        self.nhasanxuat=nhasanxuat
    @abstractmethod
    def TinhGiaBan(self):
        pass
    def KiemTraHetHan(self):
        return self.hansudung<date.today()
    def KiemTraSoLuongTon(self,soluongcan):
        return self.soluongton>=soluongcan
    def __str__(self):
        return f"[{self.mathuoc}] {self.tenthuoc} - Gia: {self.dongia} - Ton: {self.soluongton}"
class ThuocVien(Thuoc):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat,hamluong,sovienmoivi):
        super().__init__(mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat)
        self.hamluong=hamluong
        self.sovienmoivi=sovienmoivi
    def TinhGiaBan(self):
        return Decimal(str(self.dongia))
    def __str__(self):
        return (
            f"{super().__str__()} - Ham luong: {self.hamluong} - "
            f"So vien moi vi: {self.sovienmoivi}"
        )
class ThuocNuoc(Thuoc):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat,dungtich,donvidungtich):
        super().__init__(mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat)
        self.dungtich=Decimal(str(dungtich))
        self.donvidungtich=donvidungtich
    def TinhGiaBan(self):
        return Decimal(str(self.dongia))
    def __str__(self):
        return (
            f"{super().__str__()} - Dung Tich :{self.dungtich}- Don vi dung tich : {self.donvidungtich}"
            )
class ThuocTiem(Thuoc):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat,thetich,nongdo):
        super().__init__(mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat)
        self.thetich=Decimal(str(thetich))
        self.nongdo=nongdo
    def TinhGiaBan(self):
        return Decimal(str(self.dongia))
    def __str__(self):
        return(
            f"{super().__str__()} - The Tich : {self.thetich} - Nongdo : {self.nongdo}"
        )


        

