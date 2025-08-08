using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Xe4Banh
{
    public class XeTai : Xe4Banh
    {
        public XeTai(string mauxe, double trongluong) : base(mauxe, trongluong)
        {
        }
        public void ChoHangHoa()
        {
            Console.WriteLine("Đang chở hàng hóa...");
        }

        public void ShowMe()
        {
            Console.WriteLine($"Xe Tải - Màu: {Mauxe}, Trọng lượng: {TrongLuong} kg");
        }
    }
}
