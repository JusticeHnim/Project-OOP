using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Models;
using ClinicManagement.Repositories;
using ClinicManagement.Utils;
using ClinicManagement.Interfaces;
using System.Runtime.Serialization;

namespace ClinicManagement.Services
{
    public class ChanDoanService
    {
        private readonly ChanDoanRepository chanDoanRepository;
        private readonly PhieuKhamRepository phieuKhamRepository;

        public ChanDoanService(ChanDoanRepository chanDoanRepository, PhieuKhamRepository phieuKhamRepository)
        {
            this.chanDoanRepository = chanDoanRepository;
            this.phieuKhamRepository = phieuKhamRepository;
        }

        public void ThemChanDoan(ChanDoan chanDoan)
        {
            if(chanDoan == null) throw new ArgumentNullException();

            chanDoan.ThemChanDoan();
            if(chanDoanRepository.GetById(chanDoan.MaChanDoan) != null) throw new InvalidOperationException($"Ma {chanDoan.MaChanDoan} da ton tai.");
            if(phieuKhamRepository.GetById(chanDoan.MaPhieu) == null) throw new KeyNotFoundException($"Ma {chanDoan.MaPhieu} khong ton tai.");
            chanDoanRepository.Add(chanDoan);
        }

        public void CapNhatChanDoan(ChanDoan chanDoan)
        {
            if(chanDoan == null) throw new ArgumentNullException();

            if(string.IsNullOrWhiteSpace(chanDoan.MaChanDoan) || string.IsNullOrWhiteSpace(chanDoan.MaPhieu)) throw new ArgumentException("Khong de ma chan doan hoac ma phieu trong.");
            
            ChanDoan chanDoanBanDau = chanDoanRepository.GetById(chanDoan.MaChanDoan.Trim());
            if(chanDoanBanDau == null) throw new KeyNotFoundException($"Ma {chanDoan.MaChanDoan} khong ton tai.");
            if(phieuKhamRepository.GetById(chanDoan.MaPhieu.Trim()) == null) throw new KeyNotFoundException($"Ma {chanDoan.MaPhieu} khong ton tai.");  
            
            chanDoanBanDau.CapNhatChanDoan(chanDoan);
            chanDoanRepository.Update(chanDoanBanDau);
        }

        public List<ChanDoan> TimChanDoanTheoPhieu(string maPhieu)
        {
            if(string.IsNullOrWhiteSpace(maPhieu)) throw new ArgumentException("Khong de ma phieu trong.");
            return chanDoanRepository.GetAll()
                .Where(p => p.MaPhieu == maPhieu.Trim())
                .ToList();
        }
    }
}