namespace NO_OPT;

// Replaces the class BepInEx.PluginInfoProps used to generate, so the mod builds from nuget.org packages and the
// game's own BepInEx folder alone. Keep PLUGIN_VERSION in step with <Version> in NO_Optimisation.csproj.
internal static class MyPluginInfo
{
    public const string PLUGIN_GUID = "Apul.NO_Optimisation";
    public const string PLUGIN_NAME = "NO_Optimisation";
    public const string PLUGIN_VERSION = "0.35.0.0";
}
