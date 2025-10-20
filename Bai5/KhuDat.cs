using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class KhuDat
    {
        protected string DiaChi { get; set; }
        protected long GiaBan { get; set; }
        protected float DienTich { get; set; }
        public KhuDat()
        {
            DiaChi = "";
            GiaBan = 0;
            DienTich = 0;
        }
        public long Price => GiaBan;
        public float Square => DienTich;
        public string Address => DiaChi;
        public virtual int Nam => 0;
        public virtual void NhapTuFile(StreamReader sr)
        {
            DiaChi = sr.ReadLine();
            GiaBan = long.Parse(sr.ReadLine());
            DienTich = float.Parse(sr.ReadLine());
        }

        public virtual void Nhap()
        {
            Console.Write("Nhập địa chỉ: ");
            DiaChi = Console.ReadLine();
            Console.Write("Nhập giá bán: ");
            GiaBan = long.Parse(Console.ReadLine());
            Console.Write("Nhập diện tích: ");
            DienTich = float.Parse(Console.ReadLine());
        }
        public override string ToString()
        {
            string temp = $"=== Khu Đất ===\n" +
                          $"Địa chỉ: {DiaChi}\n" +
                          $"Giá bán: {GiaBan:N0}\n" + 
                          $"Diện tích: {DienTich}\n";
            return temp;
        }
    }
}
