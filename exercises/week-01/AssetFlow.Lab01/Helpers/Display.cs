using Spectre.Console;
using System.Text;
using AssetFlow.Lab01.Models;
using AssetFlow.Lab01.ViewModels;

namespace AssetFlow.Lab01.Helpers;

public static class Display
{
    public static void DisplayAsset(AssetViewModel asset)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"ID: {asset.Id.ToString()}");
        sb.AppendLine($"Name: {asset.Name?.ToString() ?? " - "}");
        sb.AppendLine($"Value: {asset.Value.ToString() }");
        sb.AppendLine($"Category: {asset.Category?.ToString() ?? " - "}");
        var panel = new Panel(new Text(sb.ToString()))
                        .Header($"[green] Asset Details [/]")
                        .Border(BoxBorder.Rounded).BorderColor(Color.Green)
                        .Expand();

        AnsiConsole.Write(panel);
    }
    public static void DisplayAssets(IEnumerable<Asset> assets)
    {
        var table = new Table();
        table.AddColumn("ID");
        table.AddColumn("Name");
        table.AddColumn("Value");
        table.AddColumn("Category");
        table.Border = TableBorder.Rounded;
        table.BorderColor(Color.Blue);
        table.Expand();
        
        foreach (var asset in assets)
        {
            table.AddRow(
                asset.Id.ToString(),
                asset.Name?.ToString() ?? " - ",
                asset.Value.ToString() ?? " - ",
                asset.Category.ToString() ?? " - "
            );
        }
        AnsiConsole.Write(table);
    }

    public static void DisplayValidationResult(ValidationResult validationResult)
    {
        if (validationResult == null || validationResult.Errors == null || validationResult.Errors.Count == 0)
            return;

        var panel = new Panel(new Text(string.Join(Environment.NewLine, validationResult.Errors)))
                        .Header($"[yellow] Validation Result [/]")
                        .Border(BoxBorder.Rounded).BorderColor(Color.Yellow)
                        .Expand();

        AnsiConsole.Write(panel);
    }
}