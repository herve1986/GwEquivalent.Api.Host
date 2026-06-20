using Microsoft.AspNetCore.Http;

namespace GwEquivalent.Application.Commons.Extensions;

public class FileStorage
{
    public static async Task<string> SaveImageAsync(IFormFile file, string folder, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(folder, fileName);

        await using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return fileName;
    }
}
