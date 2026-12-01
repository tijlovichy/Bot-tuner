using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Bottuner;

/// <summary>
/// This is the replacement for the former package.json data. This is required for all mods.
///
/// This is where we define all the metadata associated with this mod.
/// You don't have to do anything with it, other than fill it out.
/// Optional properties you don't use may be left null.
/// It is read by the mod loader when this mod is loaded.
/// </summary>
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.tijlovichy.Bot-tuner";
    public string Name { get; init; } = "Bot-tuner";
    public string Author { get; init; } = "tijlovichy";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/tijlovichy/Bot-tuner";
    public string License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class ReadJsonConfig(
        ISptLogger<ReadJsonConfig> logger,
        ModHelper modHelper, // Implement the IOnLoad interface so that this mod can do something
        BotTable botTable): IOnLoad
{
    /// <summary>
    /// This is called when this class is loaded, the order in which its loaded is set according to the type priority
    /// on the [Injectable] attribute on this class. Each class can then be used as an entry point to do
    /// things at varying times according to type priority
    /// </summary>
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // Resolve this mod's folder under SPT_Runtime/user/mods.
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        // We give the path to the mod folder and the file we want to get, giving us the config, supply the files 'type' between the diamond brackets
        var config = modHelper.GetJsonDataFromFile<ModConfig>(pathToMod, "config.json");

        logger.Success($"Read property: 'ExampleProperty' from config with value: {config.ExampleProperty}");
        logger.Info($"Bot types found: {botTable.Types.Count}");
        logger.Info(string.Join(", ", botTable.Types.Keys));

        var assault= botTable.Types["assault"];
        var look = assault.BotDifficulty["normal"].Look;
        logger.Info($"Scav (normal) before: NoGrassDist={look.NoGrassDist}, NoGreenDist={look.NoGreenDist}");
        foreach (var difficulty in assault.BotDifficulty)
        {
            var lookSettings = difficulty.Value.Look;
            lookSettings.NoGrassDist = 20;
            lookSettings.NoGreenDist = 20;
            lookSettings.GoalToFullDissapearGreen = 3;
            logger.Info($"Scav ({difficulty.Key}) changed: NoGrassDist={lookSettings.NoGrassDist}, NoGreenDist={lookSettings.NoGreenDist}");
        }

        // Return a completed task
        return Task.CompletedTask;
    }
}

// This class should represent your config structure
public record ModConfig
{
    public required string ExampleProperty { get; set; }
}
