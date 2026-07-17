using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace LuaKnight;

[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {PluginInfo.Guid} is loaded!");

        new Harmony(PluginInfo.Guid).PatchAll();

        Configs.ToggleUI = Config.Bind("General", "Toggle UI", KeyCode.F8, "Toggles the ui");

        string script_path = Path.Combine(Paths.PluginPath, "Scripts");

        DirectoryInfo script_dir = new(script_path);
        script_dir.Create();

        Explorer.SetRoot(script_dir);
    }

    private void Update()
    {
        LuaRuntime.CellEvent("update", Time.deltaTime);
    }

    private void OnGUI()
    {
        GUILayout.Label("Lua Knight");

        foreach (var entry in Explorer.CurrentEntires.OrderBy(entry => entry is FileInfo).ThenBy(entry => entry.Name))
            DrawEntry(entry);
    }

    private void DrawEntry(FileSystemInfo entry)
    {
        if (!Explorer.IsRoot && GUILayout.Button("> ../"))
            Explorer.Ascend();

        switch (entry)
        {
            case DirectoryInfo di: DrawDirectory(di); break;
            case FileInfo fi: DrawFile(fi); break;
            default: GUILayout.Button($"Unknown: {entry.Name}"); break;
        }
    }

    private void DrawDirectory(DirectoryInfo di)
    {
        if (GUILayout.Button($"> {di.Name}/"))
            Explorer.Descend(di);
    }

    private void DrawFile(FileInfo fi)
    {
        if (GUILayout.Button($"{fi.Name}"))
        {
            Explorer.SelectFile(fi);
            if (LuaRuntime.Load(fi))
            {
                Logger.LogInfo("loaded");
            }
            else 
            {
                Logger.LogInfo("failed: " + LuaRuntime.LastError);
            }
        }
    }
}

public static class Configs
{
    public static ConfigEntry<KeyCode> ToggleUI;
}
