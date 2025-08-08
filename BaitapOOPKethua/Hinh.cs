using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua
{
   public class Hinh
    {
        public string MauHinh { get; set; }
        public string MauVien { get; set; }
        public Hinh(string mauHinh, string mauVien)
        {
            MauVien = mauVien;
            MauHinh = mauHinh;
        }

        public  double TinhChuVi() => 0;
        public  double TinhDienTich() => 0;
        public void ShowMe()
        {
            Console.WriteLine($"Loại hình: {GetType().Name}");
            Console.WriteLine($"Màu viền: {MauVien}, Màu hình: {MauHinh}");
            Console.WriteLine($"Chu vi: {TinhChuVi()}");
            Console.WriteLine($"Diện tích: {TinhDienTich()}");
        }
    }
}
