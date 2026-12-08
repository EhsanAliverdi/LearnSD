using System;
using System.Text;
using Spectre.Console;
namespace AssetFlow.Lab01;
public  static class HeaderBuilder
{

    public static void PrintHeader(string title)
    {
        var _sb = new StringBuilder();
        _sb.AppendLine(title);
        _sb.AppendLine(new string('=', 50));
        AnsiConsole.MarkupLine("[green] {0}[/]", _sb.ToString());
    }


}