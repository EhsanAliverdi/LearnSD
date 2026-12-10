using System.Text;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Helpers;
using AssetFlow.Lab01.ViewModels;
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

        AssetViewModel vm = new AssetViewModel();

        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("Add Asset");
            Display.DisplayAsset(vm);
            if(!vm.ValidationResult.IsValid)
            {
                foreach (var error in vm.ValidationResult?.ErrorMessages ?? new List<string>())
                    AnsiConsole.MarkupLine($"[{Constants.errorColor}]{error}[/]");
                
            }
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an action")
                    .AddChoices(new[] { "Set ID", "Set Name", "Set Category", "Set Value", "Confirm & Save", "Cancel" })
            );

            switch (choice)
            {
                case "Set ID":
                    vm.Id = AnsiConsole.Ask<int>("Enter ID:");
                    break;
                case "Set Name":
                    vm.Name = AnsiConsole.Ask<string>("Enter Name:");
                    break;
                case "Set Category":
                    vm.Category = AnsiConsole.Prompt(
                        new SelectionPrompt<Category>()
                            .Title("Select Category")
                            .AddChoices(Enum.GetValues<Category>())
                    );
                    break;
                case "Set Value":
                    vm.Value = AnsiConsole.Ask<decimal>("Enter Value:");
                    break;
                case "Confirm & Save":
                    var _  = vm.TryToAsset(out var asset);
                    if(!_)
                    {
                        // AnsiConsole.MarkupLine($"[{Constants.errorColor}]{vm.ValidationResult?.ErrorMessage}[/]");
                        // AnsiConsole.Prompt(new TextPrompt<string>("Press enter to continue...").AllowEmpty());
                        break;
                    }
                    var result = _assetRepository.Add(asset);
                    if(!result.success)
                    {
                       vm.ValidationResult =  result.validationResult;
                        break;
                    }
                    return;
                case "Cancel":
                    return;
            }
        }


    }

   
}