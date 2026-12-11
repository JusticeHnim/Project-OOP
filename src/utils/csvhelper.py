import csv
import os

class CsvHelper():
    @staticmethod
    def LayDuongDan(tenfile):
        thumuchientai=os.path.dirname(os.path.abspath(__file__))
        thumucsrc=os.path.dirname(thumuchientai)
        thumucgoc=os.path.dirname(thumucsrc)
        thumucdata=os.path.join(thumucgoc,"SharedData")
        if not os.path.exists(thumucdata):
            os.makedirs(thumucdata)
        return os.path.join(thumucdata,tenfile)

    @staticmethod
    def DocCsv(tenfile):
        duongdan=CsvHelper.LayDuongDan(tenfile)
        if not os.path.exists(duongdan):
            return []
        danhsach=[]
        with open(duongdan,mode="r",encoding="utf-8-sig",newline="") as f:
            reader=csv.DictReader(f)
            for dong in reader:
                danhsach.append(dong)
        return danhsach

    @staticmethod
    def GhiCsv(tenfile,tieude,danhsachdong):
        duongdan=CsvHelper.LayDuongDan(tenfile)
        duongdantam=duongdan+".tmp"
        with open(duongdantam,mode="w",encoding="utf-8",newline="") as f:
            writer=csv.DictWriter(f,fieldnames=tieude)
            writer.writeheader()
            for dong in danhsachdong:
                writer.writerow(dong)
        os.replace(duongdantam,duongdan)