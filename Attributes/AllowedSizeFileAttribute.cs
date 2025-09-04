using System.ComponentModel.DataAnnotations;

namespace Game_zone.Attributes
{
    public class AllowedSizeFileAttribute(int maxSizeFile) : ValidationAttribute
    {
        private readonly int _maxSizeFile = maxSizeFile;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file) // var file = value as IFormFile;b if (file != null)
            {

                if (file.Length > _maxSizeFile)
                {
                    return new ValidationResult(
                        $"File Size '{_maxSizeFile}' is not allowed. Allowed Size: {_maxSizeFile}");
                }
            }

            return ValidationResult.Success;
        }
    }
}


