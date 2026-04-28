using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MiniFileManagerCore
{
    public class AdvancedFileOps
    {
        // =============================================
        // THAO TÁC NÂNG CAO (ADVANCED I/O) - NGƯỜI SỐ 3
        // =============================================

        // PHẦN 1: TÌM KIẾM FILE (DÙNG ĐỆ QUY)
        public List<string> SearchFiles(string rootPath, string keyword)
        {
            List<string> foundFiles = new List<string>();

            try
            {
                // 1. Tìm các file có tên chứa từ khóa trong folder hiện tại
                string[] files = Directory.GetFiles(rootPath, $"*{keyword}*");
                foundFiles.AddRange(files);

                // 2. Lấy danh sách các folder con
                string[] subDirs = Directory.GetDirectories(rootPath);

                // 3. Vào từng folder con để tìm tiếp
                foreach (string dir in subDirs)
                {
                    foundFiles.AddRange(SearchFiles(dir, keyword));
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Nếu HĐH chặn ko cho vào folder thì bỏ qua và chạy tiếp
                Console.WriteLine($"[Bo qua] Khong co quyen truy cap vao: {rootPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Loi] {ex.Message}");
            }

            return foundFiles;
        }

        // PHẦN 2: COPY THƯ MỤC & FILE (BẤT ĐỒNG BỘ)
        public async Task CopyDirectoryAsync(string sourceDir, string destDir)
        {
            try
            {
                // 1. Nếu đích đến chưa có folder này thì tạo mới
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                // 2. Lấy tất cả file ở folder gốc và copy sang folder nhận
                string[] files = Directory.GetFiles(sourceDir);
                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(destDir, fileName);

                    // Gọi hàm copy file chạy ngầm
                    await CopyFileAsync(file, destFile);
                }

                // 3. Đệ quy: Tự động copy luôn cả các folder con bên trong
                string[] subDirs = Directory.GetDirectories(sourceDir);
                foreach (string subDir in subDirs)
                {
                    string dirName = Path.GetFileName(subDir);
                    string destSubDir = Path.Combine(destDir, dirName);

                    await CopyDirectoryAsync(subDir, destSubDir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Loi Copy] {ex.Message}");
            }
        }

        // Hàm hỗ trợ copy từng file
        private async Task CopyFileAsync(string sourceFile, string destFile)
        {
            // Dùng FileStream để copy từng cục nhỏ 4KB, giúp máy ko bị đơ khi copy file lớn
            // Lệnh 'using' giúp tự động xả (giải phóng RAM) khi copy đã xong
            using (FileStream sourceStream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true))
            using (FileStream destStream = new FileStream(destFile, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, true))
            {
                await sourceStream.CopyToAsync(destStream);
            }
        }
    }
}