using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class QuanLy
    {
        public KhuDat[] DanhSach { get; set; }
        private int n { get; set; }
        public long GiaKhuDat { get; set; }
        public long GiaNhaPho { get; set; }
        public long GiaChungCu { get; set; }
        public QuanLy()
        {
            DanhSach = null;
            n = 0;
            GiaKhuDat = 0;
            GiaNhaPho = 0;
            GiaChungCu = 0;
        }
        public void NhapTuFile(string tenFile)
        {
            try
            {
                using (StreamReader sr = new StreamReader(tenFile))
                {
                    n = int.Parse(sr.ReadLine());
                    DanhSach = new KhuDat[n];
                    for (int i = 0; i < n; i++)
                    {
                        int loai = int.Parse(sr.ReadLine());
                        switch (loai)
                        {
                            case 0:
                                KhuDat temp1 = new KhuDat();
                                temp1.NhapTuFile(sr);
                                DanhSach[i] = temp1;
                                GiaKhuDat += temp1.Price;
                                break;
                            case 1:
                                NhaPho temp2 = new NhaPho();
                                temp2.NhapTuFile(sr);
                                DanhSach[i] = temp2;
                                GiaNhaPho += temp2.Price;
                                break;
                            case 2:
                                ChungCu temp3 = new ChungCu();
                                temp3.NhapTuFile(sr);
                                DanhSach[i] = temp3;
                                GiaChungCu += temp3.Price;
                                break;
                        }
                    }
                    Console.WriteLine($"Đọc file thành công và nhận {n} địa ốc từ {tenFile}");
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Không tìm thấy '{tenFile}'. Vui lòng kiểm tra lại.");
            }
        }
        public void Nhap()
        {
            Console.Write("Nhập số lượng khu đất mà Đại Phú Quản Lý: ");
            n = int.Parse(Console.ReadLine());
            DanhSach = new KhuDat[n];
            for (int i = 0; i < n; i++)
            {
                bool nhapThanhCong = false;
                do
                {
                    Console.Write("Thêm mới khu đất (0), nhà phố (1) hay chung cư (2): ");
                    string input = Console.ReadLine();
                    int loai;
                    if (int.TryParse(input, out loai))
                    {
                        switch (loai)
                        {
                            case 0:
                                KhuDat temp1 = new KhuDat();
                                temp1.Nhap();
                                DanhSach[i] = temp1;
                                GiaKhuDat += temp1.Price;
                                nhapThanhCong = true;
                                break;
                            case 1:
                                NhaPho temp2 = new NhaPho();
                                temp2.Nhap();
                                DanhSach[i] = temp2;
                                GiaNhaPho += temp2.Price;
                                nhapThanhCong = true;
                                break;
                            case 2:
                                ChungCu temp3 = new ChungCu();
                                temp3.Nhap();
                                DanhSach[i] = temp3;
                                GiaChungCu += temp3.Price;
                                nhapThanhCong = true;
                                break;
                            default:
                                Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn từ 0 đến 2.");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Dữ liệu nhập phải là một con số. Vui lòng thử lại.");
                    }

                } while (!nhapThanhCong);
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Những địa ốc của công ty: ");
            Console.WriteLine();
            foreach (var temp in DanhSach)
            {
                Console.WriteLine(temp.ToString());
            }
        }
    }
}
