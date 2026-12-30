using AssetFlow.Lab01.Models;
using Xunit;

namespace AssetFlow.Lab01.Tests;

public class AssetRepositoryTests
{


    private readonly AssetRepository _repository;

    public AssetRepositoryTests()
    {
        _repository = new AssetRepository();
    }

    [Fact]
    public void AddDuplicateId_ShouldReturnFailure()
    {
        //Arrange
        var asset = new Asset(id: 1, name: "Asset 1", category: Category.Other, value: 0m);
        //Act
        var result = _repository.Add(asset);
        //Assert
        Assert.False(result.success);
    }

    [Fact]
    public void UpdateNullAsset_ShouldReturnFailure()
    {
        //Arrange
        Asset? asset = null;

        //Act
        var result = _repository.Update(asset);

        //Assert
        Assert.False(result.success);
    }

    [Fact]
    public void UpdateNonexistentAsset_ShouldReturnFailure()
    {
        //Arrange
        var asset = new Asset(id: 12, name: "Asset 12", category: Category.Other, value: 0m);

        //Act
        var result = _repository.Update(asset);

        //Assert
        Assert.False(result.success);
    }

    [Fact]
    public void UpdateExistingAsset_ShouldReturnUpdatedDetails()
    {
        //Arrange (ID 1 is already seeded in the repository)
        var updatedAsset = new Asset(id: 1, name: "Updated Asset 1", category: Category.Other, value: 100m);

        //Act
        var result = _repository.Update(updatedAsset);
        var retrievedUpdatedAsset = _repository.FindById(1);

        //Assert
        Assert.True(result.success);
        Assert.Equal("Updated Asset 1", retrievedUpdatedAsset?.Name);
        Assert.Equal(100m, retrievedUpdatedAsset?.Value);
    }

    [Fact]
    public void ModifyRetrievedAssetUsingUpdateName_ShouldReturnUpdatedName()
    {
        //Arrange
        var asset = new Asset(id: 13, name: "Asset 1", category: Category.Other, value: 0m);
        _repository.Add(asset);

        //Act
        var retrievedAsset = _repository.FindById(13);
        if (retrievedAsset != null)
        {
            retrievedAsset.UpdateName("Modified Name For Asset 1");
        }

        var updateResult = _repository.Update(retrievedAsset);
        var retrievedUpdatedAsset = _repository.FindById(13);

        //Assert
        Assert.True(updateResult.success);
        Assert.Equal("Modified Name For Asset 1", retrievedUpdatedAsset?.Name);
    }
    [Fact]
    public void ModifyRetrievedAsset_ShouldNotModifyStoredAsset_WhenUpdateIsNotCalled()
    {
        // Arrange
        var asset = new Asset(id: 13, name: "Asset 1", category: Category.Other, value: 0m);
        var addResult = _repository.Add(asset);
        Assert.True(addResult.success);

        var retrievedAsset = _repository.FindById(13);
        Assert.NotNull(retrievedAsset);

        // Act
        retrievedAsset.UpdateName("Modified Name For Asset 1");

        // Assert
        var storedAsset = _repository.FindById(13);
        Assert.Equal("Asset 1", storedAsset?.Name);
        Assert.NotSame(retrievedAsset, storedAsset);
    }

    [Fact]
    public void ModifyingAddedAsset_ShouldNotModifyStoredAsset_WhenUpdateIsNotCalled()
    {
        // Arrange
        var asset = new Asset(id: 14, name: "Asset 14", category: Category.Other, value: 0m);
        var addResult = _repository.Add(asset);
        Assert.True(addResult.success);

        var storedAsset = _repository.FindById(14);
        Assert.NotNull(storedAsset);

        // Act
        asset.UpdateName("Modified Name For Asset 14");

        // Assert
        var storedAssetAfterUpdate = _repository.FindById(14);
        Assert.Equal("Asset 14", storedAssetAfterUpdate?.Name);
        Assert.NotSame(asset, storedAssetAfterUpdate);
    }
}