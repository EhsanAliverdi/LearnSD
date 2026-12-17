using System.Text;
using AssetFlow.Lab01;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Helpers;
using AssetFlow.Lab01.ViewModels;

namespace AssetFlow.Lab01.Menus;

public class UpdateAssetMenu : IMenu
{

    private readonly AssetRepository _assetRepository;

    public UpdateAssetMenu(AssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }


    public void Show()
    {
        while (true)
        {
            AnsiConsole.Clear();
            HeaderBuilder.PrintHeader("Update Asset");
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
                    var originalAsset = _assetRepository.FindById(id);
                    if (originalAsset == null)
                    {

                        AnsiConsole.MarkupLine("[red]Asset not found.[/]");
                        AnsiConsole.Prompt(new TextPrompt<string>("Press Enter to continue...").AllowEmpty());
                        continue;
                    }
                    else
                    {
                        var vm = new AssetViewModel(originalAsset);
   
                        bool editing = true;
                        while (editing)
                        {
                            AnsiConsole.Clear();
                            HeaderBuilder.PrintHeader("Update Asset");
                            Display.DisplayAsset(vm);
                            Display.DisplayValidationResult(vm.ValidationResult);
                            var updateChoices = AnsiConsole.Prompt(
                            new SelectionPrompt<string>()
                                .Title("Select an action")
                                .AddChoices(new[] { "Set Name", "Set Category", "Set Value", "Set Description", "Confirm & Save", "Cancel" })
                            );

                            switch (updateChoices)
                            {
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
                                case "Set Description":
                                    vm.Description = AnsiConsole.Ask<string>("Enter Description:");
                                    break;
                                case "Confirm & Save":
                                    if (!vm.TryToAsset(out var updatedAsset))
                                        break;
                                    else
                                    {
                                        var result = _assetRepository.Update(updatedAsset);
                                        if (!result.success)
                                        {
                                            vm.ValidationResult = result.validationResult;
                                            break;
                                        }
                                    }
                                    editing = false;
                                    break;
                                case "Cancel":
                                    editing = false;
                                    break;
                            }
                        }
                        AnsiConsole.Prompt(new TextPrompt<string>("Press Enter to continue...").AllowEmpty());
                    }
                    break;
                case "Back":
                    return;
            }

        }
    }

}