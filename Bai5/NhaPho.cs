using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class NhaPho : KhuDat
    {
        private int NamXayDung { get; set; }
        private int SoTang { get; set; }
        public NhaPho() : base()
        {
            NamXayDung = 0;
            SoTang = 0;
        }
        public override int Nam => NamXayDung;

        public override void NhapTuFile(StreamReader sr)
        {
            base.NhapTuFile(sr); 
            NamXayDung = int.Parse(sr.ReadLine());
            SoTang = int.Parse(sr.ReadLine());
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập năm xây dựng: ");
            NamXayDung = int.Parse(Console.ReadLine());
            Console.Write("Nhập số tầng: ");
            SoTang = int.Parse(Console.ReadLine());
        }
        public override string ToString()
        {
            string temp = base.ToString().Replace("=== Khu Đất ===", "=== Nhà Phố ===");
            temp += $"Số tầng: {SoTang}\n" +
                    $"Năm xây dựng: {NamXayDung}\n";
            return temp;
        }
    }
}
