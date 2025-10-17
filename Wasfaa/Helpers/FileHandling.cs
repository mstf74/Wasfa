using Npgsql.Replication.PgOutput.Messages;

namespace Wasfa.Helpers
{
    public static class FileHandling
    {
        private static readonly string uploadsPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads"
        );
        private static string[] validExtensions = { ".png", ".jpg" };

        public static string UploadFile(IFormFile file, string baseUrl)
        {
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);
            string fileExtension = Path.GetExtension(file.FileName);
            if (!validExtensions.Contains(fileExtension))
                return null;
            var fileName = Guid.NewGuid().ToString() + fileExtension;
            string filePath = Path.Combine(uploadsPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
                file.CopyTo(stream);
            return $"{baseUrl}/uploads/{fileName}";
        }
    }
}
