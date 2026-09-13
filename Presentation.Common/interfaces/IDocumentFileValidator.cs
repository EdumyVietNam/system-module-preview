using Microsoft.AspNetCore.Http;

namespace Presentation.Common.Interfaces;

public interface IDocumentFileValidator
{
    bool IsAllowed(IFormFile file);

    (bool Valid, string ErrorKey) Validate(IFormFile file, long maxBytes);
}
