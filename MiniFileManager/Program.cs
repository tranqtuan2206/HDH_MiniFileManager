using System;
using System.Threading.Tasks;

namespace MiniFileManagerCore
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Ép Console hiển thị được tiếng Việt có dấu
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Gọi Class chứa chức năng ra
            AdvancedFileOps ops = new AdvancedFileOps();

            Console.WriteLine("=== BAT DAU CAC TINH NANG CUA NGUOI 3 ===");

            // 1. TEST TÌM KIẾM
            Console.WriteLine("\n[1] Dang tim kiem file...");
            // Đổi E:\File VIA thành folder cần tìm
            var results = ops.SearchFiles(@"E:\File VIA", "json");
            //                    (@"Địa chỉ folder tìm", "từ khóa cần tìm");
            foreach (var r in results)
            {
                Console.WriteLine($"Tim thay: {r}");
            }

            // 2. TEST COPY BẤT ĐỒNG BỘ
            Console.WriteLine("\n[2] Dang copy toan bo folder...");

            string thuMucNguon = @"E:\File VIA"; //Folder gốc chứa file cần copy
            string thuMucDich = @"E:\HDH";       //Folder nhận file

            Console.WriteLine($"Dang copy tu {thuMucNguon} sang {thuMucDich}...");

            // Hàm chạy ngầm gán vào Task để theo dõi
            Task copyTask = ops.CopyDirectoryAsync(thuMucNguon, thuMucDich);

            // Hoạt ảnh đợi copy file
            while (!copyTask.IsCompleted)
            {
                Console.Write(".");
                await Task.Delay(500);
            }

            Console.WriteLine("\n Da copy cong!");
            Console.ReadLine();
        }
    }
}