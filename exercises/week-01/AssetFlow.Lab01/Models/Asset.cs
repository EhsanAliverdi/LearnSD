namespace AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
public class Asset
{
    public int Id { get; set; } = 0;
    public string? Name { get; set; } = string.Empty;
    public Category? Category { get; set; } = null!;
    public decimal? Value { get; set; } = 0;
    public string? Description { get; set; } = string.Empty;


    public ValidationResult Validate()
    {
        if (Id <= 0)
            return new ValidationResult(false, "ID must be greater than 0.");
        if (string.IsNullOrWhiteSpace(Name))
            return new ValidationResult(false, "Name is required.");
        if (Category == null)
            return new ValidationResult(false, "Category is required.");
        if (Value <= 0)
            return new ValidationResult(false, "Value must be greater than 0.");
        return new ValidationResult(true, string.Empty);
    }

}

