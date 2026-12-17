using System.Text;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Helpers;
    
namespace AssetFlow.Lab01.Menus;
public  class ListAssetsMenu: IMenu
{
    private readonly AssetRepository _assetRepository;

    public ListAssetsMenu(AssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }

    public void Show()
    {

        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("List Assets");
            var assets = _assetRepository.GetAll();
            Display.DisplayAssets(assets);
            
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an action")
                    .AddChoices(new[] {  "Back" })
            );

            switch (choice)
            {
                case "Back":
                    return;
            }
        }
    }
}