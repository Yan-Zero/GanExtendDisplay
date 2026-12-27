using BepInEx;
using BepInEx.Logging;
using GanExtendDisplay.Config;
using UnityEngine;

namespace GanExtendDisplay.Core;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin, IModConfig
{
    public const string PluginGuid = "ExtendDisplay";
    public const string PluginName = "ExtendDisplay";
    public const string PluginVersion = "1.0.0";

    internal static ManualLogSource? Log { get; private set; }

    public void OnBuildConfig(UINote note) => SettingsView.Build(note);

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo("Initializing [GanExtendDisplay] configuration...");
        Settings.Initialize(Config);
    }

    private void Start()
    {
        HookManager.Initialize();
        Log?.LogInfo("[GanExtendDisplay] dynamic Harmony hooks initialized.");
    }

    private void OnDestroy()
    {
        HookManager.UnpatchAll();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt))
            DisplayState.IsAltHeld = true;

        if (Input.GetKeyUp(KeyCode.LeftAlt))
            DisplayState.IsAltHeld = false;

        if (!DisplayState.IsAltHeld)
            return;

        if (Input.GetKeyUp(KeyCode.CapsLock))
            DisplayState.KeepHiddenVisible = !DisplayState.KeepHiddenVisible;

        if (Input.GetKeyUp(KeyCode.End))
            DisplayState.ModEnabled = !DisplayState.ModEnabled;

        if (Input.GetKeyUp(KeyCode.Home))
            EClass.debug.showExtra = !EClass.debug.showExtra;
    }
}
