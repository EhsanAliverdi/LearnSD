using System;
using System.Collections.Generic;
using System.Linq;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
using System.Collections.Generic;
public class AssetRepository
{
    private readonly List<Asset> _assets = new List<Asset>()
    {
        new Asset { Id = 1, Name = "Laptop", Value = 1500, Category = Category.Forklift },
        new Asset { Id = 2, Name = "Desk", Value = 300, Category = Category.Computer },
        new Asset { Id = 3, Name = "Chair", Value = 100, Category = Category.Vehicle },
        new Asset { Id = 4, Name = "Smartphone", Value = 800, Category = Category.Vehicle }
    };

    public (bool success, ValidationResult validationResult) Add(Asset asset)
    {
        if(asset == null)
            return (false, new ValidationResult(false, new List<string> { "Asset cannot be null" }));

        if(asset.Validate().IsValid == false)
            return (false, asset.Validate());
        if (_assets.Any(a => a.Id == asset.Id))
        {
            return (false, new ValidationResult(false, new List<string> { "Asset with the same ID already exists" }));
        }

        _assets.Add(asset);
        return (true, new ValidationResult(true, new List<string> { "Asset added successfully" }));
    }

    public IReadOnlyList<Asset> GetAll()
    {
        return _assets.AsReadOnly();
    }

    public Asset? FindById(int id)
    {
        var asset = _assets.FirstOrDefault(a => a.Id == id);
        if (asset == null)
            return null;
        else {
         return new Asset
         {
             Id = asset.Id,
             Name = asset.Name,
             Value = asset.Value,
             Category = asset.Category,
             Description = asset.Description
         };
        }
    
    }
}