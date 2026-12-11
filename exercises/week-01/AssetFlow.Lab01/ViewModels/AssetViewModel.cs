using AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
using System.Diagnostics.CodeAnalysis;
namespace AssetFlow.Lab01.ViewModels;

public class AssetViewModel
{

    public AssetViewModel() { }

    public AssetViewModel(Asset asset)
    {
        Id = asset.Id;
        Name = asset.Name;
        Category = asset.Category;
        Value = asset.Value;
        Description = asset.Description;
    }

    public int Id { get; set; } = 0;
    public string? Name { get; set; }
    public Category? Category { get; set; }
    public decimal? Value { get; set; }
    public string? Description { get; set; }
    public ValidationResult ValidationResult { get; set; } = new ValidationResult(false, new List<string>());



    public ValidationResult Validate()
    {

        var errors = new List<string>();
        if (Id <= 0)
            errors.Add("ID must be greater than 0.");
        if (string.IsNullOrWhiteSpace(Name))
            errors.Add("Name is required.");
        if (Value is null) 
            errors.Add("Value is required.");
        if (Value < 0)
            errors.Add("Value must be greater than or equal to 0.");
        if (Category == null)
            errors.Add("Category is required.");
        if (errors.Count > 0)
            return new ValidationResult(false, errors);
        return new ValidationResult(true, new List<string>());
    }

    public bool TryToAsset([NotNullWhen(true)] out Asset? asset)
    {

        this.ValidationResult = this.Validate();
        if (!this.ValidationResult.IsValid)
        {
            asset = null;
            return false;
        }
        asset = new Asset
        {
            Id = this.Id,
            Name = this.Name!,
            Category = this.Category!.Value,
            Value = this.Value!.Value,
            Description = this.Description ?? string.Empty
        };
        return true;
    }


}

