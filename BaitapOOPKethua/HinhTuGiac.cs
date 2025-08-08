using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua
{
    public class HinhTuGiac : Hinh
    {
        private double ChieuDai { get; set; }
        private double ChieuRong { get; set; }
        public HinhTuGiac(string mauHinh, string mauVien, double chieuDai, double chieuRong) : base(mauHinh, mauVien)
        {
            this.ChieuDai = chieuDai;
            this.ChieuRong = chieuRong;
        }

       

        public double TinhDienTich()
        {
            return ChieuDai * ChieuRong;
        }
        public void ShowMe()
        {
            Console.WriteLine($"Loại hình: {GetType().Name}");
            Console.WriteLine($"Màu viền: {MauVien}, Màu hình: {MauHinh}");
            Console.WriteLine($"Chu vi: {TinhChuVi()}");
            Console.WriteLine($"Diện tích: {TinhDienTich()}");
        }
    }
}
