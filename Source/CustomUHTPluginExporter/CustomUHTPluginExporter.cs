// Copyright ryugibo. All Rights Reserved.

using EpicGames.UHT.Tables;
using EpicGames.UHT.Utils;

namespace CustomUHTPlugin
{
    [UnrealHeaderTool]
    class Exporter
    {
        [UhtExporter(Name = "CustomUHTPlugin", Description = "Custom UHT Text Plugin", Options = UhtExporterOptions.Default, ModuleName = "CustomUHTPlugin")]
        private static void Generate(IUhtExportFactory Factory)
        {
            Factory.Session.LogInfo("CustomUHTPlugin::Generate called!!");
        }
    }
}
