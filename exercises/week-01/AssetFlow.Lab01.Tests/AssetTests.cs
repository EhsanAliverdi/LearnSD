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
    public void Asset_UpdateWithDifferentId_ShouldThrowArgumentException()
    {
        // Arrange
        var originalAsset = new Asset(1, "Laptop", Category.Computer, 1500);
        var updatedAsset = new Asset(2, "Laptop", Category.Computer, 1500);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => originalAsset.UpdateAsset(updatedAsset));
    }
}
