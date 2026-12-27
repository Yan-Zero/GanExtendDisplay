using System;
using System.Collections.Generic;
using GanExtendDisplay.Config;
using GanExtendDisplay.Hooks;
using HarmonyLib;

namespace GanExtendDisplay.Core;

internal static class HookManager
{
    private sealed record HookTarget(ModuleId Id, Type Type);

    private static readonly HookTarget[] Registry =
    [
        new(ModuleId.Chara,        typeof(CharaHover)),
        new(ModuleId.Notification, typeof(Notifications)),
        new(ModuleId.Thing,        typeof(ThingHover)),
        new(ModuleId.Interact,     typeof(Interactions)),
        new(ModuleId.Enchant,      typeof(Enchantments)),
    ];

    private static readonly Dictionary<ModuleId, Harmony> ActiveHarmonies = [];
    private static readonly Dictionary<ModuleId, Type> TargetTypes = [];

    public static void Initialize()
    {
        TargetTypes.Clear();
        foreach (var target in Registry)
            TargetTypes[target.Id] = target.Type;

        Settings.ModuleChanged += SyncModule;
        DisplayState.ModEnabledChanged += _ => SyncAll();

        SyncAll();
    }

    public static void SyncAll()
    {
        foreach (var target in Registry)
            SyncModule(target.Id);
    }

    public static void SyncModule(ModuleId id)
    {
        if (!Settings.Modules.TryGetValue(id, out var entry) || !TargetTypes.TryGetValue(id, out var hookType))
            return;

        bool wantPatched = entry.ShouldPatch;
        bool isPatched = ActiveHarmonies.ContainsKey(id);

        if (wantPatched && !isPatched)
        {
            ActiveHarmonies[id] = Harmony.CreateAndPatchAll(hookType, $"ExtendDisplay.{id}");
            Plugin.Log?.LogInfo($"Patched module: {id}");
        }
        else if (!wantPatched && isPatched)
        {
            ActiveHarmonies[id].UnpatchSelf();
            ActiveHarmonies.Remove(id);
            Plugin.Log?.LogInfo($"Unpatched module: {id}");
        }
    }

    public static void UnpatchAll()
    {
        foreach (var harmony in ActiveHarmonies.Values)
            harmony.UnpatchSelf();
        ActiveHarmonies.Clear();
    }
}
