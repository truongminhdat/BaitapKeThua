using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKethua
{
    public class HinhTron : Hinh
    {
        private double BanKinh { get; set; }

        public HinhTron(string mauHinh, string mauVien, double banKinh) : base(mauHinh, mauVien)
        {
           BanKinh = banKinh;
        }
        public double TinhChuVi()
        {
            return 2 * Math.PI * BanKinh;
        }
        public  double TinhDienTich()
        {
            return Math.PI * BanKinh * BanKinh;
        }
    }
}
