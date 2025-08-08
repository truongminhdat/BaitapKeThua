using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua.HinhThang
{
    public class HinhThang : HinhTuGiac

    {
        public double DayLon { get; set; }
        public double DayNho { get; set; }
        public double ChieuCao { get; set; }
        public HinhThang(string mauHinh, string mauVien, double daylon, double dayNho, double Chieucao) : base(mauHinh, mauVien, 0, 0)
        {
            this.DayLon = daylon;
            this.DayNho = dayNho;
            this.ChieuCao = Chieucao;
        }
        public double Tinhdientich()
        {
            return (DayLon + DayNho) * ChieuCao / 2;
        }
        public void ShowMe()
        {
            Console.WriteLine($"Hình thang màu {MauHinh}, viền {MauVien}, đáy lớn {DayLon}, đáy nhỏ {DayNho}, chiều cao {ChieuCao}");
            Console.WriteLine($"Diện tích = {TinhDienTich()}");
        }
    }
}
