using Microsoft.AspNetCore.Http;

namespace GwEquivalent.Application.Commons.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveImageAsync(
    IFormFile file,
    string folder,
    CancellationToken cancellationToken);

    Task DeleteImageAsync(
        string imageUrl,
        CancellationToken cancellationToken);
}
