using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class ChungCu : KhuDat
    {
        private int Tang { get; set; }
        public ChungCu() : base()
        {
            Tang = 0;
        }
        public override void NhapTuFile(StreamReader sr)
        {
            base.NhapTuFile(sr);
            Tang = int.Parse(sr.ReadLine());
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập số tầng: ");
            Tang = int.Parse(Console.ReadLine());
        }
        public override string ToString()
        {
            string temp = base.ToString().Replace("=== Khu Đất ===", "=== Chung Cư ===");
            temp += $"Tầng: {Tang}\n";
            return temp;
        }
    }
}
