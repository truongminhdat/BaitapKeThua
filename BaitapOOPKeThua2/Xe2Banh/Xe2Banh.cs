using BaitapOOPKeThua2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaitapOOPKeThua2.Xe2Banh
{
    public class Xe2Banh : Xe
    {
        public Xe2Banh(string mauxe, double trongLuong) : base(mauxe, trongLuong) { }
        public void Chay()
        {
            Console.WriteLine($"{GetType().Name} đang chạy...");
        }
        public void Dung()
        {
            Console.WriteLine($"{GetType().Name} đã dừng.");
        }
        public void ShowMe()
        {
            Console.WriteLine($"Xe Đạp - Màu: {Mauxe}, Trọng lượng: {TrongLuong} kg");
        }
        public void ChanChong()
        {
            Console.WriteLine($"{GetType().Name} đã chống chân.");
        }
    }
}
