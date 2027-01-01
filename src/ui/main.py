from datetime import date
from src.models.thuoc import ThuocVien, ThuocNuoc, ThuocTiem
from src.models.phieunhapthuoc import PhieuNhapThuoc
from src.models.donthuoc import ChiTietDonThuoc
from src.repositories.thuocrepository import ThuocRepository
from src.repositories.phieunhaprepository import PhieuNhapRepository
from src.repositories.donthuocrepository import DonThuocRepository
from src.repositories.hoadonrepository import HoaDonRepository
from src.repositories.thanhtoanrepository import ThanhToanRepository
from src.repositories.phieukhamreader import PhieuKhamReader
from src.services.thuocservice import ThuocService, KhoThuocService
from src.services.banhangservice import DonThuocService, HoaDonService, ThanhToanService, ThongKeService


def NhapThuocMoi():
    print("Chon loai thuoc: 1. Thuoc vien | 2. Thuoc nuoc | 3. Thuoc tiem")
    loai = input("Chon loai: ").strip()
    mathuoc = input("Ma thuoc: ").strip()
    tenthuoc = input("Ten thuoc: ").strip()
    donvi = input("Don vi: ").strip()
    dongia = input("Don gia: ").strip()
    soluongton = input("So luong ton: ").strip()
    mota = input("Mo ta: ").strip()
    hansudung = input("Han su dung (yyyy-mm-dd): ").strip()
    nhasanxuat = input("Nha san xuat: ").strip()

    if(loai == "1"):
        hamluong = input("Ham luong: ").strip()
        sovienmoivi = input("So vien moi vi: ").strip()
        return ThuocVien(mathuoc, tenthuoc, donvi, dongia, soluongton, mota, hansudung, nhasanxuat, hamluong, sovienmoivi)
    elif(loai == "2"):
        dungtich = input("Dung tich: ").strip()
        donvidungtich = input("Don vi dung tich: ").strip()
        return ThuocNuoc(mathuoc, tenthuoc, donvi, dongia, soluongton, mota, hansudung, nhasanxuat, dungtich, donvidungtich)
    elif(loai == "3"):
        thetich = input("The tich: ").strip()
        nongdo = input("Nong do: ").strip()
        return ThuocTiem(mathuoc, tenthuoc, donvi, dongia, soluongton, mota, hansudung, nhasanxuat, thetich, nongdo)
    else:
        raise ValueError("Loai thuoc khong hop le")


def MenuThuoc(thuocservice):
    while True:
        print("\n--- QUAN LY THUOC ---")
        print("1. Xem danh sach thuoc")
        print("2. Them thuoc")
        print("3. Sua thuoc")
        print("4. Xoa thuoc")
        print("5. Tim thuoc theo ma")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                ds = thuocservice.LayDanhSachThuoc()
                if(len(ds) == 0):
                    print("Danh sach trong")
                for t in ds:
                    print(" ", t)
            elif(chon == "2"):
                t = NhapThuocMoi()
                thuocservice.ThemThuoc(t)
                print("Them thuoc thanh cong")
            elif(chon == "3"):
                t = NhapThuocMoi()
                thuocservice.SuaThuoc(t)
                print("Sua thuoc thanh cong")
            elif(chon == "4"):
                ma = input("Nhap ma thuoc can xoa: ").strip()
                thuocservice.XoaThuoc(ma)
                print("Xoa thuoc thanh cong")
            elif(chon == "5"):
                ma = input("Nhap ma thuoc can tim: ").strip()
                t = thuocservice.TimThuoc(ma)
                if(t is None):
                    print("Khong tim thay thuoc")
                else:
                    print(t)
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuKho(khoservice, thuocservice):
    while True:
        print("\n--- QUAN LY KHO THUOC ---")
        print("1. Xem ton kho")
        print("2. Kiem tra du ton kho")
        print("3. Xem thuoc da het han")
        print("4. Xem thuoc sap het hang (duoi 10)")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                for t in thuocservice.LayDanhSachThuoc():
                    print(" ", t)
            elif(chon == "2"):
                ma = input("Ma thuoc: ").strip()
                sl = int(input("So luong can: ").strip())
                if(khoservice.KiemTraTonKho(ma, sl)):
                    print("Du ton kho")
                else:
                    print("Khong du ton kho")
            elif(chon == "3"):
                ds = khoservice.KiemTraThuocHetHan()
                if(len(ds) == 0):
                    print("Khong co thuoc het han")
                for t in ds:
                    print(" ", t)
            elif(chon == "4"):
                ds = khoservice.LayDanhSachThuocSapHet(10)
                if(len(ds) == 0):
                    print("Khong co thuoc sap het hang")
                for t in ds:
                    print(" ", t)
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuNhapThuoc(khoservice):
    while True:
        print("\n--- NHAP THUOC ---")
        print("1. Tao phieu nhap thuoc")
        print("2. Xem danh sach phieu nhap")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                mapn = input("Ma phieu nhap: ").strip()
                mathuoc = input("Ma thuoc: ").strip()
                soluong = input("So luong nhap: ").strip()
                dongia = input("Don gia nhap: ").strip()
                ngaynhap = input(f"Ngay nhap ({date.today().isoformat()}): ").strip() or date.today().isoformat()
                ncc = input("Nha cung cap: ").strip()
                pn = PhieuNhapThuoc(mapn, mathuoc, soluong, dongia, ngaynhap, ncc)
                khoservice.NhapThuoc(pn)
                print("Nhap thuoc thanh cong. Tong tien nhap:", pn.TinhTongTien())
            elif(chon == "2"):
                ds = khoservice.LayDanhSachPhieuNhap()
                if(len(ds) == 0):
                    print("Chua co phieu nhap nao")
                for pn in ds:
                    print(" ", pn)
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuDonThuoc(donthuocservice):
    while True:
        print("\n--- QUAN LY DON THUOC ---")
        print("1. Xem danh sach don thuoc")
        print("2. Tao don thuoc")
        print("3. Them chi tiet thuoc vao don")
        print("4. Phat thuoc")
        print("5. Huy don thuoc")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                ds = donthuocservice.LayDanhSachDonThuoc()
                if(len(ds) == 0):
                    print("Chua co don thuoc nao")
                for don in ds:
                    print(" ", don)
                    for ct in don.danhsachchitiet:
                        print("    -", ct)
            elif(chon == "2"):
                madon = input("Ma don: ").strip()
                mapk = input("Ma phieu kham: ").strip()
                ngayke = input(f"Ngay ke ({date.today().isoformat()}): ").strip() or date.today().isoformat()
                mabs = input("Ma bac si (bo trong neu lay theo phieu kham): ").strip()
                don = donthuocservice.TaoDonThuoc(madon, mapk, ngayke, mabs)
                print("Tao don thuoc thanh cong:", don)
            elif(chon == "3"):
                madon = input("Ma don: ").strip()
                mact = input("Ma chi tiet: ").strip()
                mathuoc = input("Ma thuoc: ").strip()
                soluong = input("So luong: ").strip()
                lieudung = input("Lieu dung: ").strip()
                solan = input("So lan moi ngay: ").strip()
                songay = input("So ngay dung: ").strip()
                ghichu = input("Ghi chu: ").strip()
                ct = ChiTietDonThuoc(mact, madon, mathuoc, soluong, lieudung, solan, songay, ghichu)
                donthuocservice.ThemChiTiet(madon, ct)
                print("Them chi tiet don thuoc thanh cong")
            elif(chon == "4"):
                madon = input("Ma don can phat: ").strip()
                donthuocservice.PhatThuoc(madon)
                print("Phat thuoc thanh cong")
            elif(chon == "5"):
                madon = input("Ma don can huy: ").strip()
                donthuocservice.HuyDonThuoc(madon)
                print("Huy don thuoc thanh cong")
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuHoaDon(hoadonservice):
    while True:
        print("\n--- QUAN LY HOA DON ---")
        print("1. Xem danh sach hoa don")
        print("2. Xem chi tiet hoa don")
        print("3. Tao hoa don")
        print("4. Them chi phi kham")
        print("5. Them chi phi dich vu")
        print("6. Them chi phi thuoc (tu don da phat)")
        print("7. Xoa khoan phi")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                ds = hoadonservice.LayDanhSachHoaDon()
                if(len(ds) == 0):
                    print("Chua co hoa don nao")
                for hd in ds:
                    print(" ", hd)
            elif(chon == "2"):
                mahd = input("Ma hoa don: ").strip()
                hd = hoadonservice.TimHoaDon(mahd)
                if(hd is None):
                    print("Khong tim thay hoa don")
                else:
                    hd.HienThiHoaDon()
            elif(chon == "3"):
                mahd = input("Ma hoa don: ").strip()
                mapk = input("Ma phieu kham: ").strip()
                ngaylap = input(f"Ngay lap ({date.today().isoformat()}): ").strip() or date.today().isoformat()
                hd = hoadonservice.TaoHoaDon(mahd, mapk, ngaylap)
                print("Tao hoa don thanh cong:", hd)
            elif(chon == "4"):
                mahd = input("Ma hoa don: ").strip()
                mact = input("Ma chi tiet: ").strip()
                ten = input("Ten khoan phi kham: ").strip()
                dongia = input("Don gia: ").strip()
                hoadonservice.ThemChiPhiKham(mahd, mact, ten, dongia)
                print("Them chi phi kham thanh cong")
            elif(chon == "5"):
                mahd = input("Ma hoa don: ").strip()
                mact = input("Ma chi tiet: ").strip()
                madt = input("Ma dich vu: ").strip()
                ten = input("Ten dich vu: ").strip()
                soluong = input("So luong: ").strip()
                dongia = input("Don gia: ").strip()
                hoadonservice.ThemChiPhiDichVu(mahd, mact, madt, ten, soluong, dongia)
                print("Them chi phi dich vu thanh cong")
            elif(chon == "6"):
                mahd = input("Ma hoa don: ").strip()
                madon = input("Ma don thuoc da phat: ").strip()
                hoadonservice.ThemChiPhiThuoc(mahd, madon)
                print("Them chi phi thuoc thanh cong")
            elif(chon == "7"):
                mahd = input("Ma hoa don: ").strip()
                mact = input("Ma chi tiet can xoa: ").strip()
                hoadonservice.XoaKhoanPhi(mahd, mact)
                print("Xoa khoan phi thanh cong")
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuThanhToan(thanhtoanservice):
    while True:
        print("\n--- THANH TOAN ---")
        print("1. Thanh toan tien mat")
        print("2. Thanh toan chuyen khoan")
        print("3. Xem lich su giao dich")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                matt = input("Ma thanh toan: ").strip()
                mahd = input("Ma hoa don: ").strip()
                sotiennhan = input("So tien khach dua: ").strip()
                gd = thanhtoanservice.ThanhToanTienMat(matt, mahd, sotiennhan)
                print("Thanh toan thanh cong!")
                print(gd)
            elif(chon == "2"):
                matt = input("Ma thanh toan: ").strip()
                mahd = input("Ma hoa don: ").strip()
                mathamchieu = input("Ma tham chieu: ").strip()
                nganhang = input("Ngan hang: ").strip()
                gd = thanhtoanservice.ThanhToanChuyenKhoan(matt, mahd, mathamchieu, nganhang)
                print("Thanh toan thanh cong!")
                print(gd)
            elif(chon == "3"):
                ds = thanhtoanservice.LayDanhSachGiaoDich()
                if(len(ds) == 0):
                    print("Chua co giao dich nao")
                for gd in ds:
                    print(" ", gd)
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def MenuThongKe(thongkeservice):
    while True:
        print("\n--- THONG KE ---")
        print("1. Thong ke doanh thu")
        print("2. Thong ke luot ban thuoc")
        print("3. Thong ke ton kho")
        print("4. Thuoc sap het hang (duoi 10)")
        print("5. Thuoc da het han")
        print("6. Thuoc sap het han (30 ngay)")
        print("0. Quay lai")
        chon = input("Chon: ").strip()
        try:
            if(chon == "1"):
                tong, da, chua = thongkeservice.ThongKeDoanhThu()
                print(f"Tong doanh thu: {tong}")
                print(f"Hoa don da thanh toan: {da}")
                print(f"Hoa don chua thanh toan: {chua}")
            elif(chon == "2"):
                kq = thongkeservice.ThongKeLuotBanThuoc()
                if(len(kq) == 0):
                    print("Chua co thuoc nao duoc ban")
                for ma, sl in kq.items():
                    print(f"  {ma}: {sl}")
            elif(chon == "3"):
                for t in thongkeservice.ThongKeTonKho():
                    print(" ", t)
            elif(chon == "4"):
                ds = thongkeservice.ThongKeThuocSapHetHang(10)
                if(len(ds) == 0):
                    print("Khong co thuoc sap het hang")
                for t in ds:
                    print(" ", t)
            elif(chon == "5"):
                ds = thongkeservice.ThongKeThuocDaHetHan()
                if(len(ds) == 0):
                    print("Khong co thuoc het han")
                for t in ds:
                    print(" ", t)
            elif(chon == "6"):
                ds = thongkeservice.ThongKeThuocSapHetHan(30)
                if(len(ds) == 0):
                    print("Khong co thuoc sap het han")
                for t in ds:
                    print(" ", t)
            elif(chon == "0"):
                break
            else:
                print("Lua chon khong hop le")
        except Exception as e:
            print("Loi:", e)


def main():
    thuocrepo = ThuocRepository()
    phieunhaprepo = PhieuNhapRepository()
    donthuocrepo = DonThuocRepository()
    hoadonrepo = HoaDonRepository()
    thanhtoanrepo = ThanhToanRepository()
    phieukhamreader = PhieuKhamReader()

    thuocservice = ThuocService(thuocrepo, donthuocrepo)
    khoservice = KhoThuocService(thuocrepo, phieunhaprepo)
    donthuocservice = DonThuocService(donthuocrepo, thuocrepo, phieukhamreader)
    hoadonservice = HoaDonService(hoadonrepo, donthuocrepo, thuocrepo, phieukhamreader)
    thanhtoanservice = ThanhToanService(thanhtoanrepo, hoadonrepo)
    thongkeservice = ThongKeService(hoadonrepo, donthuocrepo, thuocrepo)

    while True:
        print("\n=== QUAN LY NHA THUOC & THANH TOAN ===")
        print("1. Quan ly thuoc")
        print("2. Quan ly kho thuoc")
        print("3. Nhap thuoc")
        print("4. Quan ly don thuoc")
        print("5. Quan ly hoa don")
        print("6. Thanh toan")
        print("7. Thong ke")
        print("0. Thoat")
        chon = input("Chon chuc nang: ").strip()

        if(chon == "1"):
            MenuThuoc(thuocservice)
        elif(chon == "2"):
            MenuKho(khoservice, thuocservice)
        elif(chon == "3"):
            MenuNhapThuoc(khoservice)
        elif(chon == "4"):
            MenuDonThuoc(donthuocservice)
        elif(chon == "5"):
            MenuHoaDon(hoadonservice)
        elif(chon == "6"):
            MenuThanhToan(thanhtoanservice)
        elif(chon == "7"):
            MenuThongKe(thongkeservice)
        elif(chon == "0"):
            print("Tam biet!")
            break
        else:
            print("Lua chon khong hop le")


if __name__ == "__main__":
    main()