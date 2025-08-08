using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Xe4Banh
{
    public class XeDuLich : Xe4Banh
    {
        public XeDuLich(string mauxe, double trongluong) : base(mauxe, trongluong)
        {
        }
        public void ShowMe()
        {
            Console.WriteLine($"Xe Du lịch - Màu: {Mauxe}, Trọng lượng: {TrongLuong} kg");
        }

    }
}
