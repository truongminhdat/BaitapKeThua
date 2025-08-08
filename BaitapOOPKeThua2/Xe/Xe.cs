using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Core
{
    public class Xe
    {
        protected string Mauxe { get; set; }
        protected double TrongLuong { get; set; }
        public Xe(string mauxe, double trongluong) 
        { 
            Mauxe = mauxe;
           TrongLuong = trongluong;
        }
    }
}
