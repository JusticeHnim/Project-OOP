using ClinicManagement.Repositories;
using ClinicManagement.Models;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;

public class PhieuKhamService
{
    private readonly PhieuKhamRepository phieuKhamRepository;

    public PhieuKhamService(PhieuKhamRepository phieuKhamRepository)
    {
        this.phieuKhamRepository = phieuKhamRepository;
    }

    public List<PhieuKham> LayDanhSachPhieuKham()
    {
        return phieuKhamRepository.GetAll();
    }

    public void TaoPhieuKham(PhieuKham phieuKham)
    {
        if(phieuKham == null) throw new ArgumentNullException();

        /*
        if(string.IsNullOrWhiteSpace(phieuKham.MaPhieu)) throw new ArgumentException("Khong de trong ma phieu.");
        if(string.IsNullOrWhiteSpace(phieuKham.MaBenhNhan)) throw new ArgumentException("Khong de trong ma benh nhan.");
        if(string.IsNullOrWhiteSpace(phieuKham.MaBacSi)) throw new ArgumentException("Khong de trong ma bac si.");
        if(string.IsNullOrWhiteSpace(phieuKham.MaKhoa)) throw new ArgumentException("Khong de trong ma khoa.");
        if(string.IsNullOrWhiteSpace(phieuKham.MaPhong)) throw new ArgumentException("Khong de trong ma phong.");
        */
        //Kiem tra them ngay kham 

        if(!phieuKham.KiemTraThongTin()) throw new Exception("Thong tin khong day du"); // ap dung IsNullOrWhiteSpace vao

        PhieuKham phieuKhamDuLieu = phieuKhamRepository.GetById(phieuKham.MaPhieu);
        if(phieuKhamDuLieu != null) throw new InvalidOperationException("Da ton tai ma phieu nay.");
        

    }
}