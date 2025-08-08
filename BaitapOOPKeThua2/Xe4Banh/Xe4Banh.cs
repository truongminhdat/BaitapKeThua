using BaitapOOPKeThua2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Xe4Banh
{
    public class Xe4Banh : Xe
    {
        public Xe4Banh(string mauxe, double trongluong) : base(mauxe, trongluong)
        {
        }
        public void ChoSep()
        {
            Console.WriteLine("Đang chở sếp đi công tác...");
        }
       
    }
}
