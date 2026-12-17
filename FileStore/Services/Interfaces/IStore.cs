namespace FileStore.Services.Interfaces
{
    public interface IStore
    {
        Task<object> UploadAsync(IFormFile formFile);
        Task<object> DownloadAsync(Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}
