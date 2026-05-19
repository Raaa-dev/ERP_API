using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Linq;

public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _extensions;
    public AllowedExtensionsAttribute(string[] extensions)
    {
        _extensions = extensions;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var files = value as List<IFormFile>;
        if (files == null || files.Count == 0)
        {
            return ValidationResult.Success; // Required can handle empty case
        }

        foreach (var file in files)
        {
            var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_extensions.Contains(extension))
            {
                return new ValidationResult($"File {file.FileName} has an invalid extension. Allowed: {string.Join(", ", _extensions)}");
            }
        }

        return ValidationResult.Success;
    }
}
