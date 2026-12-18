using System.Text;
using AssetFlow.Lab01.Models;
using Spectre.Console;

namespace AssetFlow.Lab01.Menus;

public  class MainMenu: IMenu
{
    private readonly AssetRepository _assetRepository;

    public MainMenu(AssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }

    public void Show()
    {

        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("ASSET FLOW -- ASSET Register");
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an option:")
                    .AddChoices(new[] {
                    "Add Asset",
                    "Update Asset",
                    "List Assets",
                    "Find Asset by ID",
                    "Exit"
                    }));

            switch (choice)
            {
                case "Add Asset":
                    new Menus.AddAssetMenu(_assetRepository).Show();
                    break;
                case "Update Asset":
                    new Menus.UpdateAssetMenu(_assetRepository).Show();
                    break;
                case "List Assets":
                    new Menus.ListAssetsMenu(_assetRepository).Show();
                    break;
                case "Find Asset by ID":
                    new Menus.FindAssetMenu(_assetRepository).Show();
                    break;
                case "Exit":
                    AnsiConsole.Clear();
                    return;
                default:
                    AnsiConsole.MarkupLine("[red]Invalid choice[/]");
                    break;
            }
        }
    }
}