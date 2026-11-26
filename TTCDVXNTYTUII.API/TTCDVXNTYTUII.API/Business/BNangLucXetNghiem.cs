using TTCDVXNTYTUII.API.Models;

namespace TTCDVXNTYTUII.API.Business
{
    public class BNangLucXetNghiem
    {

        public async Task<string> SaveImage(IFormFile file) {
            if (file == null || file.Length == 0)
                return string.Empty;
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "uploads-folder", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            var filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
                await stream.FlushAsync(); // Đảm bảo ghi xong 100% xuống đĩa
            }
            return fileName;
        }

    }
}
