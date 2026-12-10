using System.Text;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Helpers;
namespace AssetFlow.Lab01.Menus;

public  class AddAssetMenu
{
    private readonly AssetRepository _assetRepository;
    
    public AddAssetMenu(AssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }
    
    
    public void Show()
    {

        Asset asset = new Asset();
        bool confirmed = false;
        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("Add Asset");
            Display.DisplayAsset(asset);
            if(!asset.Validate().IsValid && confirmed)
            {
                AnsiConsole.MarkupLine($"[{Constants.errorColor}]Asset is not valid. {asset.Validate().ErrorMessage} [/]");
            }
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an action")
                    .AddChoices(new[] { "Set ID", "Set Name", "Set Category", "Set Value", "Confirm & Save", "Cancel" })
            );

            switch (choice)
            {
                case "Set ID":
                    asset.Id = AnsiConsole.Ask<int>("Enter ID:");
                    break;
                case "Set Name":
                    asset.Name = AnsiConsole.Ask<string>("Enter Name:");
                    break;
                case "Set Category":
                    asset.Category = AnsiConsole.Prompt(
                        new SelectionPrompt<Category>()
                            .Title("Select Category")
                            .AddChoices(Enum.GetValues<Category>())
                    );
                    break;
                case "Set Value":
                    asset.Value = AnsiConsole.Ask<decimal>("Enter Value:");
                    break;
                case "Confirm & Save":
                    var _  = asset.Validate();
                    confirmed = true;
                    if(!_.IsValid)
                    {
                        AnsiConsole.MarkupLine($"[{Constants.errorColor}]{_.ErrorMessage}[/]");
                        AnsiConsole.Prompt(new TextPrompt<string>("Press enter to continue...").AllowEmpty());
                        break;
                    }
                    var result = _assetRepository.Add(asset);
                    if(!result.Item1)
                    {
                        AnsiConsole.MarkupLine($"[{Constants.errorColor}]{result.Item2}[/]");
                        AnsiConsole.Prompt(new TextPrompt<string>("Press enter to continue...").AllowEmpty());
                        break;
                    }
                    return;
                case "Cancel":
                    return;
            }
        }


    }

   
}