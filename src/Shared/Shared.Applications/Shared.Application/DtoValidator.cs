using System.ComponentModel.DataAnnotations;

namespace Shared.Application;

public static class DtoValidator
{
    public static void Validate<T>(T dto)
    {
        var context = new ValidationContext(dto, null, null);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(dto, context, results, validateAllProperties: true);

        if (!isValid)
        {
            var errors = string.Join("; ", results.Select(r => r.ErrorMessage));
            throw new ValidationException(errors);
        }
    }
}