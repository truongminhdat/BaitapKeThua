using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua
{
    public class HinhTamGiac : Hinh
    {
        protected double a, b, c;
        public HinhTamGiac(string mauHinh, string mauVien, double a, double b, double c) : base(mauHinh, mauVien)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public double TinhChuVi()
        {
            return a + b + c;
        }
        public  double TinhDienTich()
        {
            double p = TinhChuVi() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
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
