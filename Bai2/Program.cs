using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    using System;
    using System.IO;

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập đường dẫn đến thư mục hiện tại: ");
            string directoryPath = Console.ReadLine();
            if (Directory.Exists(directoryPath))
            {
                Console.WriteLine("Các thư mục con:");
                string[] subdirectories = Directory.GetDirectories(directoryPath);
                foreach (string subdir in subdirectories)
                {

                    Console.WriteLine(Path.GetFileName(subdir));
                }

                Console.WriteLine("Các tập tin:");
                string[] files = Directory.GetFiles(directoryPath);
                foreach (string file in files)
                {
                    Console.WriteLine(Path.GetFileName(file));
                }
            }
            else
            {
                Console.WriteLine("Đường dẫn không tồn tại hoặc không hợp lệ, kết thúc chương trình.");
            }
        }
    }
}
