using System;
using System.Diagnostics;
using Ui;
using ImGuiNET;
using ClickableTransparentOverlay;
using games;



namespace games
{
    public class Program
    {
        static void Main(string[] args)
        {

           

            RenderClass ova = new RenderClass();
            ova.Start().Wait();
            Memo.FindGame();





        }
        
    }
}




/* dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
 * 
 * Compila tudo junto
*/