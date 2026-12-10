using System;
using System.Collections.Generic;
using System.Linq;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
public class AssetRepository
{
    private readonly List<Asset> _assets = new List<Asset>()
    {
        new Asset { Id = 1, Name = "Laptop", Value = 1500, Category = Category.Forklift },
        new Asset { Id = 2, Name = "Desk", Value = 300, Category = Category.Computer },
        new Asset { Id = 3, Name = "Chair", Value = 100, Category = Category.Vehicle },
        new Asset { Id = 4, Name = "Smartphone", Value = 800, Category = Category.Vehicle }
    };

    public (bool, string) Add(Asset asset)
    {
        if(asset == null)
            return (false, "Asset cannot be null");

        if(asset.Validate().IsValid == false)
            return (false, asset.Validate().ErrorMessage);
        if (_assets.Any(a => a.Id == asset.Id))
        {
            return (false, "Asset with the same ID already exists");
        }

        _assets.Add(asset);
        return (true, "Asset added successfully");
    }

    public List<Asset> GetAll()
    {
        return _assets;
    }

    public Asset? FindById(int id)
    {
        return _assets.FirstOrDefault(a => a.Id == id);
    }
}