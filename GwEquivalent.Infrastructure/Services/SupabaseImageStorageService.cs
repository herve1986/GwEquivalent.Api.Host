using GwEquivalent.Application.Commons.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace GwEquivalent.Application.Commons.Services;

public sealed class SupabaseImageStorageService : IImageStorageService
{
    private const string BucketName = "images";

    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    private readonly Supabase.Client _supabase;
    private readonly IConfiguration _configuration;

    public SupabaseImageStorageService(
        Supabase.Client supabase,
        IConfiguration configuration)
    {
        _supabase = supabase;
        _configuration = configuration;
    }

    public async Task<string> SaveImageAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw new ArgumentException("L'image est obligatoire.");
        }

        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            throw new ArgumentException(
                "Seuls les formats JPG, PNG et WebP sont autorisés.");
        }

        const long maximumSize = 5 * 1024 * 1024;

        if (file.Length > maximumSize)
        {
            throw new ArgumentException(
                "L'image ne peut pas dépasser 5 Mo.");
        }

        var extension = Path
            .GetExtension(file.FileName)
            .ToLowerInvariant();

        var fileName = $"{Guid.NewGuid():N}{extension}";

        var normalizedFolder = folder
            .Trim('/')
            .Replace("\\", "/");

        var storagePath = string.IsNullOrWhiteSpace(normalizedFolder)
            ? fileName
            : $"{normalizedFolder}/{fileName}";

        await using var memoryStream = new MemoryStream();

        await file.CopyToAsync(
            memoryStream,
            cancellationToken);

        var bytes = memoryStream.ToArray();

        await _supabase.Storage
        .From(BucketName)
        .Upload(
            bytes,
            storagePath,
            new Supabase.Storage.FileOptions
            {
                Upsert = false
        });

        var supabaseUrl = _configuration["Supabase:Url"]
            ?? throw new InvalidOperationException(
                "Supabase:Url n'est pas configuré.");

        return
            $"{supabaseUrl.TrimEnd('/')}/storage/v1/object/public/{BucketName}/{storagePath}";
    }

    public async Task DeleteImageAsync(
    string imageUrl,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return;
        }

        var supabaseUrl = _configuration["Supabase:Url"]
            ?? throw new InvalidOperationException(
                "Supabase:Url n'est pas configuré.");

        var publicPrefix =
            $"{supabaseUrl.TrimEnd('/')}/storage/v1/object/public/{BucketName}/";

        if (!imageUrl.StartsWith(
                publicPrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var storagePath = imageUrl[publicPrefix.Length..];

        storagePath = Uri.UnescapeDataString(storagePath);

        if (string.IsNullOrWhiteSpace(storagePath))
        {
            return;
        }

        await _supabase.Storage
            .From(BucketName)
            .Remove([storagePath]);
    }
}
