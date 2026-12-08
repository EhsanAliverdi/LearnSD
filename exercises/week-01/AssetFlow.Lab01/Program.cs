using System.Text;
using AssetFlow.Lab01.Models;
using Spectre.Console;
using AssetFlow.Lab01.Menus;




Console.OutputEncoding = Encoding.UTF8;

AssetRepository assetRepository = new AssetRepository();
MainMenu mainMenu = new MainMenu(assetRepository);
mainMenu.Show();
