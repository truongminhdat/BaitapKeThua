using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua.HinhThoi
{
    public class HinhThoi : HinhTuGiac
    {
        private double Duongcheo1;
        private double Duongcheo2;
        public HinhThoi(string mauHinh, string mauVien,double duongcheo1, double duongcheo2) : base(mauHinh, mauVien, 0, 0)
        {
            this.Duongcheo1 = duongcheo1;
            this.Duongcheo2 = duongcheo2;
        }
        public double TinhDienTich()
        {
            return (Duongcheo1 * Duongcheo2) / 2;
        }
        public void ShowMe()
        {
            Console.WriteLine($"Hình Thoi màu {MauHinh}, viền {MauVien},DuongCheo1 { Duongcheo1} , DuongCheo2 { Duongcheo2 }");
            Console.WriteLine($"Diện tích = {TinhDienTich()}");
        }
    }
}
