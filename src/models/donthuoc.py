from decimal import Decimal

class ChiTietDonThuoc:
    def __init__(self, machitiet, madon, mathuoc, soluong, lieudung, solanmoingay, songaydung, ghichu=""):
        self.machitiet = machitiet
        self.madon = madon
        self.mathuoc = mathuoc
        self.soluong = int(soluong)
        self.lieudung = lieudung
        self.solanmoingay = int(solanmoingay)
        self.songaydung = int(songaydung)
        self.ghichu = ghichu

    def KiemTraHopLe(self):
        if not self.machitiet or not self.mathuoc:
            return False
        return self.soluong > 0 and self.solanmoingay > 0 and self.songaydung > 0

    def TinhThanhTien(self, dongia):
        return self.soluong * Decimal(str(dongia))

    def __str__(self):
        return f"{self.machitiet} - {self.mathuoc} - SL: {self.soluong} - {self.lieudung} ({self.solanmoingay} lan/ngay x {self.songaydung} ngay)"


class DonThuoc:
    def __init__(self, madon, maphieukham, ngayke, mabacsi, trangthai="ChoPhat", danhsachchitiet=None):
        self.madon = madon
        self.maphieukham = maphieukham
        self.ngayke = ngayke
        self.mabacsi = mabacsi
        self._trangthai = trangthai
        self.danhsachchitiet = danhsachchitiet or []

    @property
    def trangthai(self):
        return self._trangthai

    @trangthai.setter
    def trangthai(self, value):
        if value not in ["ChoPhat", "DaPhat", "DaHuy"]:
            raise ValueError("Trang thai khong hop le")
        if self._trangthai != "ChoPhat":
            raise ValueError("Don da phat hoac da huy thi khong doi duoc")
        self._trangthai = value

    def ThemChiTiet(self, chitiet):
        if not chitiet.KiemTraHopLe():
            raise ValueError("Chi tiet khong hop le")
        for ct in self.danhsachchitiet:
            if ct.mathuoc == chitiet.mathuoc:
                raise ValueError("Thuoc da co trong don")
        self.danhsachchitiet.append(chitiet)

    def XoaChiTiet(self, machitiet):
        for ct in self.danhsachchitiet:
            if ct.machitiet == machitiet:
                self.danhsachchitiet.remove(ct)
                return

    def KiemTraTonKho(self, dsthuoc):
        for ct in self.danhsachchitiet:
            du = False
            for t in dsthuoc:
                if t.mathuoc == ct.mathuoc and t.soluongton >= ct.soluong:
                    du = True
            if not du:
                return False
        return True

    def CapNhatTrangThai(self, trangthaimoi):
        self.trangthai = trangthaimoi

    def __str__(self):
        return f"{self.madon} - PK: {self.maphieukham} - {self.ngayke} - BS: {self.mabacsi} - {self.trangthai}"