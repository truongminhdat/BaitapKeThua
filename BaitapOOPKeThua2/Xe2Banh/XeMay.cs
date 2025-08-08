using BaitapOOPKeThua2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Xe2Banh
{
    public class XeMay : Xe2Banh
    {
        public XeMay(string mauxe, double trongluong) : base(mauxe, trongluong)
        {
        }
        public void DoXang()
        {
            Console.WriteLine($"{GetType().Name} đang đổ xăng...");
        }
    }
}
