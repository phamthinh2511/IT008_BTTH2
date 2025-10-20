using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class Program
    {
        static void TongGiaTri(QuanLy Cty)
        {
            string GiaKD = $"Tổng giá trị khu đất: {Cty.GiaKhuDat:N0}";
            string GiaNP = $"Tổng giá trị nhà phố: {Cty.GiaNhaPho:N0}";
            string GiaCC = $"Tổng giá trị chung cư: {Cty.GiaChungCu:N0}";

            Console.WriteLine(GiaKD);
            Console.WriteLine(GiaNP);
            Console.WriteLine(GiaCC);

        }
        static List<KhuDat> TimKiem1(QuanLy Cty)
        {
            List<KhuDat> List1 = new List<KhuDat>();
            foreach (var item in Cty.DanhSach)
            {
                if (item == null)
                    continue;
                bool isKhuDat = item is KhuDat;
                bool isNhaPho = item is NhaPho;
                if (isKhuDat)
                {
                    if (item.Square >= 100.0)
                    {
                        List1.Add(item);
                    }
                }
                if (isNhaPho)
                {
                    if (item.Square >= 60.0 && item.Nam >= 2019)
                    {
                        List1.Add(item);
                    }
                }
            }
            return List1;
        }
        static List<KhuDat> TimKiem2(QuanLy Cty)
        {
            Console.Write("Vui lòng nhập địa chỉ cần tìm kiếm: ");
            string DiaChiCanTim = Console.ReadLine();
            Console.Write("Vui lòng nhập giá bán tối đa: ");
            long GiaCanTim = long.Parse(Console.ReadLine());
            Console.Write("Vui lòng nhập diện tích tối thiểu: ");
            float DienTichCanTim = float.Parse(Console.ReadLine());
            List<KhuDat> List2 = new List<KhuDat>();
            foreach(KhuDat item in Cty.DanhSach)
            {
                bool isDungLoai = item is NhaPho || item is ChungCu;
                bool isDiaChiFound = !string.IsNullOrEmpty(item.Address) && item.Address.IndexOf(DiaChiCanTim, StringComparison.OrdinalIgnoreCase) >= 0;
                bool isGiaBanHopLe = GiaCanTim >= item.Price;
                bool isDienTichHopLe = DienTichCanTim <= item.Square;
                if (isDungLoai && isDiaChiFound && isGiaBanHopLe && isDienTichHopLe)
                {
                    List2.Add(item);
                }
            }
            return List2;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            QuanLy Cty = new QuanLy();
            Cty.NhapTuFile("data2.txt");
            Cty.Xuat();
            TongGiaTri(Cty);
            List<KhuDat> List1 = TimKiem1(Cty);
            // Tìm kiếm Khu Đất và Nhà Phố
            Console.Write("Danh sách các khu đất có diện tích > 100m2 hoặc là nhà phố mà có diện tích >60m2 và năm xây dựng >= 2019 :");
            if (List1.Count > 0)
            {
                
                Console.WriteLine();
                Console.WriteLine();
                foreach (var item in List1)
                {
                    Console.WriteLine(item.ToString());
                }
            }
            else
            {
                Console.WriteLine("Không tìm thấy.");
            }
            // Tìm kiếm Nhà Phố hay Chung Cư theo yêu cầu người dùng
            Console.WriteLine("=== Tìm kiếm Chung Cư hay Nhà Phố với điều kiện mà người dùng yêu cầu ===");
            List<KhuDat> List2 = TimKiem2(Cty);
            Console.Write("Nhà Phố và Chung Cư được tìm thấy theo yều cầu: ");
            if (List2.Count > 0)
            {
                Console.WriteLine();
                foreach(KhuDat item in List2)
                {
                    Console.WriteLine(item.ToString());
                }
            }
            else
            {
                Console.WriteLine("Không tìm thấy địa ốc nào!");
            }
        }
    }
}
