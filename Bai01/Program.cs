using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai01
{
    internal class Program
    {
        static void PrintHeader()
        {
            Console.WriteLine("Sun\tMon\tTue\tWed\tThur\tFri\tSat");
        }
        static System.DateTime Nhap()
        {
            Console.Write("Nhập năm: ");
            int Year = int.Parse(Console.ReadLine());
            while (Year < 1)
            {
                Console.Write("Năm không hợp lệ, nhập lại: ");
                Year = int.Parse(Console.ReadLine());
            }
            Console.Write("Nhập tháng: ");
            int Month = int.Parse(Console.ReadLine());
            while (Month < 1 || Month > 12)
            {
                Console.Write("Tháng không hợp lệ, nhập lại: ");
                Month = int.Parse(Console.ReadLine());
            }
            System.DateTime date = new System.DateTime(Year, Month, 1);
            return date;
        }
        static void Process()
        {
            System.DateTime now = Nhap();
            DayOfWeek thu = now.DayOfWeek;
            int tempmonth = now.Month;
            int tempyear = now.Year;
            int[,] mat = new int[6, 7];
            int i = 0;
            int j = 0;
            switch((int)thu)
            {
                case 0:
                    mat[0, 0] = 1;
                    j = 1;
                    break;
                case 1:
                    mat[0, 1] = 1;
                    j = 2;
                    break;
                case 2:
                    mat[0, 2] = 1;
                    j = 3;
                    break;
                case 3:
                    mat[0, 3] = 1;
                    j = 4;
                    break;
                case 4:
                    mat[0, 4] = 1;
                    j = 5;
                    break;
                case 5:
                    mat[0, 5] = 1;
                    j = 6;
                    break;
                case 6:
                    mat[0, 6] = 1;
                    i = 1;
                    break;
            }
            now = now.AddDays(1);
            for(; i < 6; i++)
            {
                bool flag1 = false;
                for(; j < 7; j++)
                {
                    mat[i, j] = now.Day;
                    now = now.AddDays(1);
                    if (tempmonth != now.Month || tempyear != now.Year)
                    {
                        flag1 = true;
                        break;
                    }
                    
                }
                j = 0;
                if (flag1 == true) break;
            }
            PrintHeader();
            for (int a = 0; a < 6; a++)
            {
                for (int b = 0; b < 7; b++)
                {
                    if (mat[a,b] == 0)
                    {
                        Console.Write(" \t");
                    }
                    else
                    {
                        Console.Write(mat[a,b] + "\t");
                    }
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Process();
        }
    }
}
