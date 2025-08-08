using BaitapOOPKeThua2.Xe2Banh;
using BaitapOOPKeThua2.Xe4Banh;

namespace BaitapOOPKeThua2
{

    class Program
    {
        static void Main()
        {
            XeDap h1 = new XeDap("Mau do", 23);
            h1.ShowMe();
            h1.Chay();
            h1.Dung();
            Console.WriteLine("--------");
            XeMay xeMay = new XeMay("Mau do", 26);
            xeMay.ShowMe();
            xeMay.Chay();
            xeMay.Dung();
            xeMay.DoXang();
            Console.WriteLine("--------");
            XeDuLich xeDuLich = new XeDuLich("Xe du lịch màu đỏ", 27);
            xeDuLich.ShowMe();
            xeDuLich.ChoSep();
            Console.WriteLine("--------");
            XeTai xeTai = new XeTai("Xe tai mau do", 68);
            xeTai.ChoHangHoa();
            xeTai.ShowMe();
        }
    }
}
