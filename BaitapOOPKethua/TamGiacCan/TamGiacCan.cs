using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua.TamGiacCan
{
    public class TamGiacCan : HinhTamGiac
    {
        private double CanhBen;
        private double CanhDay;

        public TamGiacCan(string mauHinh, string mauVien, double canhBen, double canhDay) : base(mauHinh, mauVien, canhBen,canhBen, canhDay) 
        {
            this.CanhBen = canhBen;
            this.CanhDay = canhDay;
        }

        public double TinhDienTich()
        {
            double chieuCao = Math.Sqrt(CanhBen * CanhBen - (CanhDay / 2) * (CanhDay / 2));
            return (CanhDay * chieuCao) / 2;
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
