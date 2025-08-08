using BaitapOOPKethua;
using BaitapOOPKethua.HinhThang;
using BaitapOOPKethua.HinhThoi;
using BaitapOOPKethua.TamGiacCan;
using BaitapOOPKethua.TamGiacVuong;
using System;

namespace HinhHoc
{
   
    class Program
    {
        static void Main()
        {
            Hinh h1 = new HinhTron("Đỏ", "Vàng", 5);
            HinhTamGiac h2 = new HinhTamGiac("Xanh", "Trắng", 2, 3, 5);
            TamGiacCan h3 = new TamGiacCan("Xanh", "Trắng", 4.0, 6.0);
            TamGiacVuong h4 = new TamGiacVuong("Do", "Den", 2.0, 3.0);
            HinhTuGiac h5 = new HinhTuGiac("Do", "Den", 4.5, 6.5);
            HinhThang h6 = new HinhThang("Do", "Xam", 2, 3, 5);
            HinhThoi h7 = new HinhThoi("Den", "Trang", 2, 5);
            h1.ShowMe(); Console.WriteLine();
            h2.ShowMe(); Console.WriteLine();
            h3.ShowMe(); Console.WriteLine();
            h4.ShowMe(); Console.WriteLine();
            h5.ShowMe(); Console.WriteLine();
            h6.ShowMe(); Console.WriteLine();
            h7.ShowMe(); Console.WriteLine();
        }
    }
}
