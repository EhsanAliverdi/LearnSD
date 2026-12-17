using System.Text;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Helpers;
using AssetFlow.Lab01.ViewModels;

namespace AssetFlow.Lab01.Menus;

public class FindAssetMenu: IMenu
{
    private readonly AssetRepository _assetRepository;

    public FindAssetMenu(AssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }
    public void Show()
    {

        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("Find Asset by ID");
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an action")
                    .AddChoices(new[] { "Search by ID", "Back" })
            );

            switch (choice)
            {
                case "Search by ID":
                    AnsiConsole.Clear();
                    HeaderBuilder.PrintHeader("Find Asset by ID");
                    int id = AnsiConsole.Ask<int>("Enter Asset ID:");
                    var asset = _assetRepository.FindById(id);
                    if (asset == null)
                    {
                        
                        AnsiConsole.MarkupLine("[red]Asset not found.[/]");
                        AnsiConsole.Prompt(new TextPrompt<string>("Press Enter to continue...").AllowEmpty());
                        continue;
                    }
                    else
                    {
                        AnsiConsole.Clear();
                        HeaderBuilder.PrintHeader("Find Asset by ID");
                        var vm = new AssetViewModel (asset);
                        Display.DisplayAsset(vm);
                        AnsiConsole.Prompt(new TextPrompt<string>("Press Enter to continue...").AllowEmpty());
                    }
                    break;
                case "Back":
                    return;
            }
 
        }

    }
}