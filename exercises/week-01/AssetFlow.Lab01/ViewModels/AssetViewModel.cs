using AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
namespace AssetFlow.Lab01.ViewModels;
public class AssetViewModel
{

    public AssetViewModel() {}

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



    public bool TryToAsset(out Asset? asset)
    {
        asset = new Asset
        {
            Id = this.Id ,
            Name = this.Name ?? string.Empty,
            Category = this.Category ?? default,
            Value = this.Value ?? 0,
            Description = this.Description ?? string.Empty
        };
        var validation = asset.Validate();
        ValidationResult = validation;
        if (validation.IsValid)
            return true;
        else
        {
            asset = null;
            return false;
        }
    }


}

