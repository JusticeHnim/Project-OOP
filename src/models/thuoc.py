from abc import ABC, abstractmethod
from decimal import Decimal
from datetime import date

class Thuoc(ABC):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat):
        if(not mathuoc or not tenthuoc):
            raise ValueError("Ma thuoc va ten thuoc khong duoc rong")
        self.mathuoc=mathuoc
        self.tenthuoc=tenthuoc
        self.donvi=donvi
        self.dongia=dongia
        self.soluongton=soluongton
        self.mota=mota
        self.hansudung=hansudung
        self.nhasanxuat=nhasanxuat

    @property
    def dongia(self):
        return self._dongia

    @dongia.setter
    def dongia(self,value):
        gia=Decimal(str(value))
        if(gia<0):
            raise ValueError("Don gia va so luong ton khong duoc am")
        self._dongia=gia

    @property
    def soluongton(self):
        return self._soluongton

    @soluongton.setter
    def soluongton(self,value):
        sl=int(value)
        if(sl<0):
            raise ValueError("Don gia va so luong ton khong duoc am")
        self._soluongton=sl

    @property
    def hansudung(self):
        return self._hansudung

    @hansudung.setter
    def hansudung(self,value):
        if isinstance(value,str):
            self._hansudung=date.fromisoformat(value)
        else:
            self._hansudung=value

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
        self.dungtich=dungtich
        self.donvidungtich=donvidungtich

    @property
    def dungtich(self):
        return self._dungtich

    @dungtich.setter
    def dungtich(self,value):
        dt=Decimal(str(value))
        if(dt<=0):
            raise ValueError("Dung tich phai lon hon 0")
        self._dungtich=dt

    def TinhGiaBan(self):
        return Decimal(str(self.dongia))

    def __str__(self):
        return (
            f"{super().__str__()} - Dung Tich :{self.dungtich}- Don vi dung tich : {self.donvidungtich}"
        )

class ThuocTiem(Thuoc):
    def __init__(self,mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat,thetich,nongdo):
        super().__init__(mathuoc,tenthuoc,donvi,dongia,soluongton,mota,hansudung,nhasanxuat)
        self.thetich=thetich
        self.nongdo=nongdo

    @property
    def thetich(self):
        return self._thetich

    @thetich.setter
    def thetich(self,value):
        tt=Decimal(str(value))
        if(tt<=0):
            raise ValueError("The tich phai lon hon 0")
        self._thetich=tt

    def TinhGiaBan(self):
        return Decimal(str(self.dongia))

    def __str__(self):
        return (
            f"{super().__str__()} - The Tich : {self.thetich} - Nongdo : {self.nongdo}"
        )