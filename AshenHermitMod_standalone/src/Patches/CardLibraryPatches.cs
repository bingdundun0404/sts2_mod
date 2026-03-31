using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using AshenHermitMod.Models.CardPools;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Nodes.Screens.PauseMenu;
using MegaCrit.Sts2.Core.Runs;

namespace AshenHermitMod.Patches;

[HarmonyPatch(typeof(NCardLibrary))]
public static class CardLibraryPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(NCardLibrary.OnSubmenuOpened))]
    public static bool OnSubmenuOpenedPrefix(NCardLibrary __instance)
    {
        CharacterModel? currentCharacter = GetCurrentCharacter(__instance);
        DebugLog($"NCardLibrary.OnSubmenuOpened prefix current={currentCharacter?.Id.Entry ?? "null"} pool={currentCharacter?.CardPool?.GetType().Name ?? "null"}");
        if (currentCharacter?.CardPool is not EntomancerCardPool)
        {
            return true;
        }

        OpenEntomancerLibrary(__instance, currentCharacter);
        return false;
    }

    [HarmonyFinalizer]
    [HarmonyPatch(nameof(NCardLibrary.OnSubmenuOpened))]
    public static Exception? OnSubmenuOpenedFinalizer(NCardLibrary __instance, Exception? __exception)
    {
        if (__exception == null)
        {
            return null;
        }

        CharacterModel? currentCharacter = GetCurrentCharacter(__instance);
        DebugLog($"NCardLibrary.OnSubmenuOpened finalizer exception={__exception.GetType().FullName}: {__exception.Message} current={currentCharacter?.Id.Entry ?? "null"}");
        if (currentCharacter?.CardPool is not EntomancerCardPool)
        {
            return __exception;
        }

        try
        {
            OpenEntomancerLibrary(__instance, currentCharacter);
            return null;
        }
        catch
        {
            return __exception;
        }
    }

    private static CharacterModel? GetCurrentCharacter(NCardLibrary library)
    {
        IRunState? runState = AccessTools.Field(typeof(NCardLibrary), "_runState").GetValue(library) as IRunState;
        return GetCurrentCharacter(runState);
    }

    private static CharacterModel? GetCurrentCharacter(IRunState? runState)
    {
        Player? localPlayer = LocalContext.GetMe(runState);
        if (localPlayer != null)
        {
            return localPlayer.Character;
        }

        if (runState?.Players.Count > 0)
        {
            return runState.Players[0].Character;
        }

        return null;
    }

    private static void OpenEntomancerLibrary(NCardLibrary instance, CharacterModel currentCharacter)
    {
        NCardLibraryGrid grid = AccessTools.Field(typeof(NCardLibrary), "_grid").GetValue(instance) as NCardLibraryGrid
            ?? throw new InvalidOperationException("NCardLibrary _grid was null.");
        DebugLog("OpenEntomancerLibrary: grid ok");
        grid.RefreshVisibility();
        DebugLog("OpenEntomancerLibrary: visibility refreshed");

        object? searchBar = AccessTools.Field(typeof(NCardLibrary), "_searchBar").GetValue(instance);
        AccessTools.Method(searchBar!.GetType(), "ClearText")!.Invoke(searchBar, Array.Empty<object>());
        DebugLog("OpenEntomancerLibrary: search cleared");

        Dictionary<NCardPoolFilter, Func<CardModel, bool>> poolFilters =
            (Dictionary<NCardPoolFilter, Func<CardModel, bool>>)AccessTools.Field(typeof(NCardLibrary), "_poolFilters").GetValue(instance)!;
        NCardPoolFilter miscFilter =
            (NCardPoolFilter)AccessTools.Field(typeof(NCardLibrary), "_miscPoolFilter").GetValue(instance)!;

        foreach (NCardPoolFilter filter in poolFilters.Keys)
        {
            filter.IsSelected = filter == miscFilter;
        }
        DebugLog($"OpenEntomancerLibrary: pool filters={poolFilters.Count}");

        miscFilter.Loc = currentCharacter.CardsModifierDescription;
        poolFilters[miscFilter] = (CardModel card) => card.Pool is EntomancerCardPool;

        UntickAll<NCardTypeTickbox>(instance, "_cardTypeFilters", "IsTicked");
        UntickAll<NCardRarityTickbox>(instance, "_rarityFilters", "IsTicked");
        UntickAll<NCardCostTickbox>(instance, "_costFilters", "IsTicked");

        SetBoolField(instance, "_typeSorter", "IsDescending", value: true);
        SetBoolField(instance, "_raritySorter", "IsDescending", value: true);
        SetBoolField(instance, "_costSorter", "IsDescending", value: true);
        SetBoolField(instance, "_alphabetSorter", "IsDescending", value: true);
        SetBoolField(instance, "_viewUpgrades", "IsTicked", value: false);
        SetBoolField(instance, "_viewStats", "IsTicked", value: false);
        SetBoolField(instance, "_viewMultiplayerCards", "IsTicked", value: true);

        grid.ShowStats = false;
        grid.IsShowingUpgrades = false;
        AccessTools.Method(typeof(NCardLibrary), "UpdateFilter", new[] { typeof(bool) })!
            .Invoke(instance, new object[] { false });
        DebugLog("OpenEntomancerLibrary: UpdateFilter(false) invoked");
    }

    private static void UntickAll<TTickbox>(object instance, string dictFieldName, string propertyName)
        where TTickbox : class
    {
        object dictionaryObject = AccessTools.Field(instance.GetType(), dictFieldName).GetValue(instance)!;
        PropertyInfo property = typeof(TTickbox).GetProperty(propertyName)!;

        foreach (object entry in (System.Collections.IEnumerable)dictionaryObject)
        {
            object key = entry.GetType().GetProperty("Key")!.GetValue(entry)!;
            property.SetValue(key, false);
        }
    }

    private static void SetBoolField(object instance, string fieldName, string propertyName, bool value)
    {
        object target = AccessTools.Field(instance.GetType(), fieldName).GetValue(instance)!;
        target.GetType().GetProperty(propertyName)!.SetValue(target, value);
    }

    private static void DebugLog(string message)
    {
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "ashen_hermit_debug.log");
            File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch
        {
        }
    }
}

[HarmonyPatch(typeof(NPauseMenu))]
public static class PauseMenuPatches
{
    [HarmonyPrefix]
    [HarmonyPatch("OnCompendiumButtonPressed")]
    public static bool OnCompendiumButtonPressedPrefix(NPauseMenu __instance)
    {
        IRunState? runState = AccessTools.Field(typeof(NPauseMenu), "_runState").GetValue(__instance) as IRunState;
        CharacterModel? currentCharacter = GetCurrentCharacter(runState);
        DebugLog($"NPauseMenu.OnCompendiumButtonPressed current={currentCharacter?.Id.Entry ?? "null"} pool={currentCharacter?.CardPool?.GetType().Name ?? "null"}");
        if (currentCharacter?.CardPool is not EntomancerCardPool)
        {
            return true;
        }

        NSubmenuStack stack = (NSubmenuStack)AccessTools.Field(typeof(NSubmenu), "_stack").GetValue(__instance)!;
        NCardLibrary cardLibrary = stack.GetSubmenuType<NCardLibrary>();
        cardLibrary.Initialize(runState!);
        DebugLog("NPauseMenu.OnCompendiumButtonPressed: pushing NCardLibrary directly");
        stack.Push(cardLibrary);
        return false;
    }

    private static CharacterModel? GetCurrentCharacter(IRunState? runState)
    {
        Player? localPlayer = LocalContext.GetMe(runState);
        if (localPlayer != null)
        {
            return localPlayer.Character;
        }

        if (runState?.Players.Count > 0)
        {
            return runState.Players[0].Character;
        }

        return null;
    }

    private static void DebugLog(string message)
    {
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "ashen_hermit_debug.log");
            File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch
        {
        }
    }
}
