namespace AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
public class Asset 
{
    public int Id { get; init; } = 0;
    public string Name { get; set; } = string.Empty;
    public Category Category { get; set; } = default!;
    public decimal Value { get; set; } = 0;
    public string? Description { get; set; } = string.Empty;

    public Asset(){}
    public Asset(int id, string name, Category category, decimal value, string? description = "")
    {
        this.Id = id;
        this.Name = name;
        this.Category = category;
        this.Value = value;
        this.Description = description;
    }


    public ValidationResult Validate()
    {
        
        var errors = new List<string>();
        if (Id <= 0)
            errors.Add("ID must be greater than 0.");
        if (string.IsNullOrWhiteSpace(Name))
            errors.Add("Name is required.");
        if (Value < 0)
            errors.Add("Value must be greater than or equal to 0.");
        if (errors.Count > 0)
            return new ValidationResult(false, errors);
        return new ValidationResult(true, new List<string>());
    }

}

