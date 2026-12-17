using FileStore.Models;
using FileStore.Services.Interfaces;

namespace FileStore.Services
{
    public class Store : IStore
    {
        private readonly FilestoreContext _context;

        public Store(FilestoreContext context)
        {
            _context = context;
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            using var memoryStream = new MemoryStream();
            await formFile.CopyToAsync(memoryStream);

            var file = new Models.File
            {
                Id = Guid.NewGuid(),
                FileData = memoryStream.ToArray(),
                FileName = formFile.FileName,
                ContenType = formFile.ContentType,
                RegTime = DateTime.Now
            };

            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();

            return "Sikeres mentés!";
        }

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if (file == null)
                {
                    return "Nincs találat!";
                }

                return file;
            }

            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var file = await _context.Files.FindAsync(id);

            if (file is null)
            {
                return false;
            }

            _context.Files.Remove(file);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
