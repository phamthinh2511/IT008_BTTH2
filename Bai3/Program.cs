using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    internal class Program
    {
        static void PrintMatrix(int[,] mat, int m, int n)
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(mat[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        static bool FindNum(int[,] mat, int m, int n, int find)
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (mat[i, j] == find)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static void PrintPosition(int[,] mat, int m, int n, int find)
        {
            if (!FindNum(mat, m, n, find))
            {
                Console.WriteLine("Không tìm thấy {0} trong ma trận", find);
                return;
            }
            else
            {
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (mat[i, j] == find)
                        {
                            Console.WriteLine("Hàng {0} cột {1}", i + 1, j + 1);
                        }
                    }
                }
            }
        }
        static bool isPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        static void PrintPrime(int[,] mat, int m, int n)
        {
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (isPrime(mat[i, j]))
                    {
                        Console.Write(mat[i, j] + " ");
                    }
                }
            }
            Console.WriteLine();
        }
        static List<int> PrintLineWithMostPrime(int[,] mat, int m, int n)
        {

            List<int> line = new List<int>();
            List<int> PrimeEachLine = new List<int>();
            int max = 0;
            for (int i = 0; i < m; i++)
            {
                int count = 0; 
                for (int j = 0; j < n; j++)
                {
                    if (isPrime(mat[i, j]))
                    {
                        count++;
                    }
                }
                if (count > max) 
                    max = count;
                PrimeEachLine.Add(count);
            }
            int l = 1;
            foreach (int i in PrimeEachLine)
            {
                if (i == max)
                {
                    line.Add(l);
                }
                l++;
            }
            return line;
        }
        static void Menu(int[,] mat, int m, int n)
        {
            Console.WriteLine("==== Menu ====");
            Console.WriteLine("Các chức năng của chương trình:");
            Console.WriteLine("1. In ma trận ra màn hình");
            Console.WriteLine("2. Tìm kiếm một phần tử trong ma trận");
            Console.WriteLine("3. Xuất các phần tử là số nguyên tố");
            Console.WriteLine("4. Tìm những hàng có nhiều số nguyên tố nhất");
            Console.WriteLine("0. Kết thúc chương trình");
            Console.Write("Nhập chức năng: ");
            int control = int.Parse(Console.ReadLine());
            do
            {
                switch (control)
                {
                    case 1:
                        Console.WriteLine("Ma trận đã nhập là: ");
                        PrintMatrix(mat, m, n);
                        break;
                    case 2:
                        Console.Write("Nhập số cần tìm trong ma trận: ");
                        int find = int.Parse(Console.ReadLine());
                        Console.WriteLine("Số {0} xuất hiện tại:", find);
                        PrintPosition(mat, m, n, find);
                        break;
                    case 3:
                        Console.Write("Các số nguyên tố trong ma trận là: ");
                        PrintPrime(mat, m, n);
                        break;
                    case 4:
                        List<int> line = PrintLineWithMostPrime(mat, m, n);
                        if (line.Count == 0)
                        {
                            Console.WriteLine("Không có dòng nào chứa số nguyên tố.");
                            break;
                        }
                        Console.Write("Dòng chứa nhiều số nguyên tố nhất là dòng thứ: ");
                        foreach (int i in line)
                        {
                            Console.Write(i + " ");
                        }
                        Console.WriteLine();
                        break;
                }
                Console.Write("Nhập chức năng: ");
                control = int.Parse(Console.ReadLine());
            } while (control != 0);
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int m, n;
            Console.Write("Nhập số hàng của ma trận: ");
            m = int.Parse(Console.ReadLine());
            Console.Write("Nhập số cột của ma trận: ");
            n = int.Parse(Console.ReadLine());
            if (m == 0 || n == 0)
            {
                Console.WriteLine("Ma trận rỗng, kết thúc chương trình.");
                return;
            }
            int[,] mat = new int[m, n];
            Console.WriteLine("Nhập các phần tử trong ma trận: ");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    mat[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Menu(mat, m, n);
        }
    }
}
