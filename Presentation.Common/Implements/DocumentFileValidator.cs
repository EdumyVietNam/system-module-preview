using Microsoft.AspNetCore.Http;
using Presentation.Common.Interfaces;

namespace Presentation.Common.Utilities;

public class DocumentFileValidator : IDocumentFileValidator
{
    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/bmp",
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".bmp",
        ".pdf", ".doc", ".docx"
    };

    public bool IsAllowed(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return false;
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return false;
        }

        return AllowedMimeTypes.Contains(file.ContentType);
    }

    public (bool Valid, string ErrorKey) Validate(IFormFile file, long maxBytes)
    {
        if (file == null || file.Length == 0)
        {
            return (false, "invalid_request");
        }

        if (file.Length > maxBytes)
        {
            return (false, "document_too_large");
        }

        if (!IsAllowed(file))
        {
            return (false, "invalid_document_file");
        }

        return (true, string.Empty);
    }
}
