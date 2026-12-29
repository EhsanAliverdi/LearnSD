namespace AssetFlow.Lab01.Models;

using AssetFlow.Lab01.Helpers;
public class Asset : IComparable<Asset>
{
    public int Id { get; }
    public string Name { get; private set; } = string.Empty;
    public Category Category { get; private set; } = default!;
    public decimal Value { get; private set; } = 0;
    public string? Description { get; private set; } = string.Empty;


    public Asset(int id, string name, Category category, decimal value, string? description = "")
    {

        if (id <= 0)
            throw new ArgumentException("ID must be greater than 0.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (!Enum.IsDefined(typeof(Category), category))
            throw new ArgumentException("Category must be specified.", nameof(category));
        if (value < 0)
            throw new ArgumentException("Value must be greater than or equal to 0.", nameof(value));

        this.Id = id;
        this.Name = name.Trim();
        this.Category = category;
        this.Value = value;
        this.Description = description?.Trim();
    }

    public Asset(Asset asset) : this(asset?.Id ?? throw new ArgumentNullException(nameof(asset)), asset.Name, asset.Category, asset.Value, asset.Description) // Copy constructor and Constructor chaining
    {

    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        Name = name.Trim();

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


    public void UpdateAsset(Asset updatedAsset)
    {
        if (updatedAsset == null)
            throw new ArgumentNullException(nameof(updatedAsset));

        if (updatedAsset.Id != this.Id)
            throw new ArgumentException("Updated asset ID does not match the current asset ID.", nameof(updatedAsset));

        var validationResult = updatedAsset.Validate();
        if (!validationResult.IsValid)
            throw new ArgumentException("Updated asset is not valid.", nameof(updatedAsset));


        UpdateName(updatedAsset.Name);
        Category = updatedAsset.Category;
        Value = updatedAsset.Value;
        Description = updatedAsset.Description;
    }

    public int CompareTo(Asset? other)
    {
        if (other is null) return 1;
        if (ReferenceEquals(this, other)) return 0;

        int result = Id.CompareTo(other.Id);
        if (result != 0) return result;

        result = string.Compare(Name, other.Name, StringComparison.Ordinal);
        if (result != 0) return result;

        result = Value.CompareTo(other.Value);
        if (result != 0) return result;

        result = string.Compare(Description, other.Description, StringComparison.Ordinal);
        if (result != 0) return result;

        return Category.CompareTo(other.Category);
    }


}

