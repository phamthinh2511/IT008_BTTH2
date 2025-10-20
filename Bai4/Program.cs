using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class PhanSo
    {
        public int tuso { get; set; }
        public int mauso { get; set; }
        private int UCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        public PhanSo(int tu, int mau)
        {
            if (mau < 0)
            {
                tuso = -tu;
                mauso = -mau;
            }
            else
            {
                tuso = tu;
                mauso = mau;
            }
            int ucln = UCLN(tu, mau);
            tuso /= ucln;
            mauso /= ucln;
        }

        public static PhanSo operator + (PhanSo ps1, PhanSo ps2)
        {
            int tuSoMoi = ps1.tuso * ps2.mauso + ps2.tuso * ps1.mauso;
            int mauSoMoi = ps1.mauso * ps2.mauso;
            return new PhanSo(tuSoMoi, mauSoMoi);
        }
        public static PhanSo operator - (PhanSo ps1, PhanSo ps2)
        {
            int tuSoMoi = ps1.tuso * ps2.mauso - ps2.tuso * ps1.mauso;
            int mauSoMoi = ps1.mauso * ps2.mauso;
            return new PhanSo(tuSoMoi, mauSoMoi);
        }
        public static PhanSo operator * (PhanSo ps1, PhanSo ps2)
        {
            int tuSoMoi = ps1.tuso * ps2.tuso;
            int mauSoMoi = ps1.mauso * ps2.mauso;
            return new PhanSo(tuSoMoi, mauSoMoi);
        }
        public static PhanSo operator / (PhanSo ps1, PhanSo ps2)
        {
            if (ps2.tuso == 0)
            {
                throw new ArgumentException("Lỗi chia cho 0.");
            }
            int tuSoMoi = ps1.tuso * ps2.mauso;
            int mauSoMoi = ps1.mauso * ps2.tuso;
            return new PhanSo(tuSoMoi, mauSoMoi);
        }
        public override string ToString()
        {
            return $"{tuso}/{mauso}";
        }
    }
    internal class Program
    {
        static void NhapHaiPhanSo()
        {
            Console.WriteLine("Nhập phân số đầu tiên.");
            Console.Write("Nhập tử số: ");
            int tu1 = int.Parse(Console.ReadLine());
            Console.Write("Nhập mẫu số: ");
            int mau1 = int.Parse(Console.ReadLine());
            while (mau1 == 0)
            {
                Console.Write("Mẫu không được bằng 0, vui lòng nhập lại: ");
                mau1 = int.Parse(Console.ReadLine());
            }
            PhanSo phanso1 = new PhanSo(tu1, mau1);
            Console.WriteLine("Nhập phân số thứ hai.");
            Console.Write("Nhập tử số: ");
            int tu2 = int.Parse(Console.ReadLine());
            Console.Write("Nhập mẫu số: ");
            int mau2 = int.Parse(Console.ReadLine());
            while (mau2 == 0)
            {
                Console.Write("Mẫu không được bằng 0, vui lòng nhập lại: ");
                mau2 = int.Parse(Console.ReadLine());
            }
            PhanSo phanso2 = new PhanSo(tu2, mau2);
            Console.WriteLine("Tổng hai phân số: " + (phanso1 + phanso2).ToString());
            Console.WriteLine("Hiệu hai phân số: " + (phanso1 - phanso2).ToString());
            Console.WriteLine("Tích hai phân số: " + (phanso1 * phanso2).ToString());
            Console.WriteLine("Thương hai phân số: " + (phanso1 / phanso2).ToString());
        }
        static void DayPhanSo()
        {
            Console.Write("Nhập số lượng phân số trong dãy: ");
            int n = int.Parse(Console.ReadLine());
            PhanSo[] arr = new PhanSo[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhập tử số: ");
                int tu = int.Parse(Console.ReadLine());
                Console.Write("Nhập mẫu số: ");
                int mau = int.Parse(Console.ReadLine());
                while (mau == 0)
                {
                    Console.Write("Mẫu số không hợp lệ vui lòng nhập lại: ");
                    mau = int.Parse(Console.ReadLine());
                }
                arr[i] = new PhanSo(tu, mau);
            }
            arr = Sort(arr, n);
            Console.Write("Phân số lớn nhất trong dãy là: ");
            Console.WriteLine(arr[n - 1].ToString());
            Console.WriteLine("Dãy phân số sau khi sắp xếp là: ");
            foreach (var temp in arr)
            {
                Console.Write(temp.ToString() + " ");
            }
        }
        static PhanSo[] Sort(PhanSo[] arr, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                int min_idx = i;
                for (int j = i + 1; j < n; j++)
                {
                    PhanSo temp = arr[i] - arr[j];
                    if (temp.tuso > 0)
                    {
                        min_idx = j;
                    }
                }
                PhanSo tempo = arr[i];
                arr[i] = arr[min_idx];
                arr[min_idx] = tempo;
            }
            return arr;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            NhapHaiPhanSo();
            DayPhanSo();
        }
    }
}
