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
        if (asset == null)
            return (false, new ValidationResult(false, new List<string> { "Asset cannot be null" }));

        var validationResult = asset.Validate();
        if (validationResult.IsValid == false)
            return (false, validationResult);
        if (_assets.Any(a => a.Id == asset.Id))
        {
            return (false, new ValidationResult(false, new List<string> { "Asset with the same ID already exists" }));
        }

        var _asset = new Asset(
            asset.Id,
            asset.Name,
            asset.Category,
            asset.Value,
            asset.Description
        );
        _assets.Add(_asset);
        return (true, new ValidationResult(true, new List<string> { "Asset added successfully" }));
    }

    public (bool success, ValidationResult validationResult) Update(Asset updatedAsset)
    {
        var validationResult = updatedAsset.Validate();
        if (validationResult.IsValid == false)
            return (false, validationResult);
        var asset = this.FindById(updatedAsset.Id);
        if (asset == null)
        {
            return (false, new ValidationResult(false, new List<string> { "Asset with the same ID does not exist" }));
        }

        asset.Name = updatedAsset.Name;
        asset.Category = updatedAsset.Category;
        asset.Value = updatedAsset.Value;
        asset.Description = updatedAsset.Description;
        return (true, new ValidationResult(true, new List<string> { "Asset updated successfully" }));
    }



    public IReadOnlyList<Asset> GetAll()
    {
        var assetsCopy = _assets.Select(a => new Asset(
            a.Id,
            a.Name,
            a.Category,
            a.Value,
            a.Description
        )).ToList();


        return assetsCopy.AsReadOnly();
    }

    public Asset? FindById(int id)
    {
        var asset = _assets.FirstOrDefault(a => a.Id == id);
        if (asset == null)
            return null;
        else
        {
            return new Asset(
                asset.Id,
                asset.Name,
                asset.Category,
                asset.Value,
                asset.Description
            );
        }

    }

    public bool TryFindById(int id, out Asset? asset)
    {
        var assetOriginal = this.FindById(id);
        
        if (assetOriginal == null)
        {
            asset = null;
            return false;
        }
        else
        {
            asset = new Asset(
                assetOriginal.Id,
                assetOriginal.Name,
                assetOriginal.Category,
                assetOriginal.Value,
                assetOriginal.Description
            );
            return true;
        }
    }
}