using System;
using System.Collections.Generic;
using System.Linq;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
using AssetFlow.Lab01.Helpers;
using System.Collections.Generic;
public class AssetRepository
{

    private readonly Dictionary<int, Asset> _asset = new Dictionary<int, Asset>()
    {
        { 1, new Asset(1, "Laptop", Category.Forklift, 1500) },
        { 2, new Asset(2, "Desk", Category.Computer, 300) },
        { 3, new Asset(3, "Chair", Category.Vehicle, 100) },
        { 4, new Asset(4, "Smartphone", Category.Vehicle, 800) }
    };


    public (bool success, ValidationResult validationResult) Add(Asset asset)
    {
        if (asset == null)
            return (false, new ValidationResult(false, new List<string> { "Asset cannot be null" }));

        var validationResult = asset.Validate();
        if (validationResult.IsValid == false)
            return (false, validationResult);
        if (_asset.ContainsKey(asset.Id))
        {
            return (false, new ValidationResult(false, new List<string> { "Asset with the same ID already exists" }));
        }

        var newAsset = new Asset(asset);
        _asset.Add(newAsset.Id, newAsset);
        return (true, new ValidationResult(true, new List<string> { "Asset added successfully" }));
    }

    public (bool success, ValidationResult validationResult) Update(Asset updatedAsset)
    {
         
        if (updatedAsset == null)
            return (false, new ValidationResult(false, new List<string> { "Asset cannot be null" }));

        var validationResult = updatedAsset.Validate();
        if (validationResult.IsValid == false)
            return (false, validationResult);
        var asset = _asset.TryGetValue(updatedAsset.Id, out var existingAsset) ? existingAsset : null;
        if (asset == null)
        {
            return (false, new ValidationResult(false, new List<string> { "Asset with the same ID does not exist" }));
        }

        existingAsset.UpdateAsset(updatedAsset);
        return (true, new ValidationResult(true, new List<string> { "Asset updated successfully" }));
    }

    

    public IReadOnlyList<Asset> GetAll()
    {
        var assetsCopy = _asset.Values.Select(a => new Asset(a)).ToList();
        return assetsCopy.AsReadOnly();
    }

    public Asset? FindById(int id)
    {
        var asset = _asset.TryGetValue(id, out var existingAsset) ? existingAsset : null;
        if (asset == null)
            return null;
        else
        {
            return new Asset(asset);
        }

    }

    public bool TryFindById(int id, out Asset? asset)
    {
        asset = id > 0 ? FindById(id) : null;
        return asset != null;
    }
}