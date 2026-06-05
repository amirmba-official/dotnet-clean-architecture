using System.ComponentModel.DataAnnotations;

namespace Origin.Presentation.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class AllowedFileTypeAttribute : ValidationAttribute
{
    private readonly string[] _extensions;
    private readonly string[] _mimeTypes;

    public AllowedFileTypeAttribute(string[] extensions, string[] mimeTypes)
    {
        _extensions = extensions.Select(e => e.ToLowerInvariant()).ToArray();
        _mimeTypes = mimeTypes.Select(m => m.ToLowerInvariant()).ToArray();
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        if (value is not IFormFile file)
            return new ValidationResult("فایل نامعتبر است.");

        // check extension
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !_extensions.Contains(extension))
        {
            return new ValidationResult(
                $"فرمت فایل مجاز نیست. فرمت‌های مجاز: {string.Join(", ", _extensions)}"
            );
        }

        // check MIME type
        var contentType = file.ContentType.ToLowerInvariant();
        if (!_mimeTypes.Contains(contentType))
        {
            return new ValidationResult(
                $"نوع فایل معتبر نیست. نوع‌های مجاز: {string.Join(", ", _mimeTypes)}"
            );
        }

        return ValidationResult.Success;
    }
}
