using AssetFlow.Lab01.Models;
using Xunit;

namespace AssetFlow.Lab01.Tests;

public class UnitTest1
{
    [Fact]
    public void Constructor_ValidName_ShouldTrimName()
    {
        // Arrange
        var name = "  Laptop  ";

        // Act
        var asset = new Asset(
            1, name, Category.Computer, 1500);

        // Assert
        Assert.Equal("Laptop", asset.Name);
    }

    [Fact]
    public void Constructor_RecievesIdZero_ShouldThrowArgumentException()
    {
        // Arrange
        var id = 0;
        var name = "Laptop";
        var category = Category.Computer;
        var value = 1500;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Asset(id, name, category, value));
    }

    [Fact]
    public void Constructor_RecievesNegativeValue_ShouldThrowArgumentException()
    {
        // Arrange
        var id = 1;
        var name = "Laptop";
        var category = Category.Computer;
        var value = -1500;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Asset(id, name, category, value));
    }

    [Fact]
    public void Constructor_ReceivesUndefinedCategory_ShouldThrowArgumentException()
    {
        // Arrange
        var id = 1;
        var name = "Laptop";
        var category = (Category)(-1);
        var value = 1500;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Asset(id, name, category, value));
    }

    [Fact]
    public void Constructor_ReceivesNull_ShouldThrowArgumentException()
    {
        // Arrange
        Asset asset = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Asset(asset));
    }

    [Fact]
    public void UpdateAsset_WithDifferentId_ThrowsAndLeavesOriginalUnchanged()
    {
        // Arrange
        var original = new Asset(1, "Laptop", Category.Computer, 1500, "Office laptop");
        var snapshot = new Asset(original); // state before the update attempt
        var updated = new Asset(2, "Monitor", Category.Furniture, 300, "Desk monitor");

        // Act
        var ex = Assert.Throws<ArgumentException>(() => original.UpdateAsset(updated));

        // Assert
        Assert.Equal("updatedAsset", ex.ParamName);
        Assert.Equal(0, original.CompareTo(snapshot)); // CompareTo checks every property
    }
}
