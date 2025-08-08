using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua.TamGiacVuong
{
    public class TamGiacVuong : HinhTamGiac
    {
        private double canhVuong;
        private double canhVuongConLai;
        public TamGiacVuong(string mauHinh, string mauVien, double canhvuong, double canhvuongconlai) : base(mauHinh, mauVien, canhvuong, canhvuong, canhvuongconlai)
        {
          this.canhVuong = canhvuong;
          this.canhVuongConLai = canhvuongconlai;
        }
        public double TinhDienTich()
        {
            return (canhVuong * canhVuongConLai) / 2;
        }

        public void ShowMe()
        {
            Console.WriteLine($"Loại hình: {GetType().Name}");
            Console.WriteLine($"Màu viền: {MauVien}, Màu hình: {MauHinh}");
            Console.WriteLine($"Diện tích: {TinhDienTich()}");
        }
    }

}