using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Security;

namespace FileStore.Controllers
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : Controller
    {
        private readonly IStore _store;

        public FileStoreController(IStore store)
        {
            _store = store;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _store.UploadAsync(formFile);
           
            if(up is null)
            {
                return StatusCode(404, new {message = up});
            }

            return StatusCode(201, new {message = up});
        }

        [HttpGet("download")]

        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _store.DownloadAsync(id) as Models.File;

            if(download is null)
            {
                return StatusCode(404, new { download });
            }

            return File(download.FileData, download.ContenType, download.FileName);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var delete = await _store.DeleteAsync(id);

            if (!delete)
            {
                return StatusCode(404, new { message = "Nincs találat!" });
            }

            return StatusCode(200, new { message = "Sikeres törlés!" });
        }

    }
}
