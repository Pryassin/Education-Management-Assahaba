namespace QuranSchool.Application.Features.Files.Upload;

/// <summary>
/// The file types students may upload. The type is read from the content, because a file name
/// or the type sent by the client can be wrong or faked.
/// </summary>
internal sealed record FileType(string ContentType, string[] Extensions, byte[] Signature)
{
    private static readonly FileType[] Allowed =
    [
        new("application/pdf", [".pdf"], "%PDF-"u8.ToArray()),
        new("image/jpeg", [".jpg", ".jpeg"], [0xFF, 0xD8, 0xFF]),
        new("image/png", [".png"], [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
    ];

    public static async Task<FileType?> DetectAsync(Stream content, CancellationToken cancellationToken)
    {
        var start = new byte[8];
        var length = await content.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;

        return Array.Find(Allowed, type => start.AsSpan(0, length).StartsWith(type.Signature));
    }

    /// <summary>Removes any folder, and corrects the extension if it does not fit the content.</summary>
    public string CleanFileName(string fileName, int maxLength)
    {
        var name = fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..].Trim();
        var extension = Path.GetExtension(name);
        var baseName = Path.GetFileNameWithoutExtension(name);

        if (!Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            extension = Extensions[0];
        }

        if (string.IsNullOrWhiteSpace(baseName))
        {
            baseName = "file";
        }

        var room = maxLength - extension.Length;
        return (baseName.Length > room ? baseName[..room] : baseName) + extension;
    }
}
