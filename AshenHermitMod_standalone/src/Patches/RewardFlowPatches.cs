using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Screens;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace AshenHermitMod.Patches;

internal static class RewardFlowDebugLog
{
    public static void Write(string message)
    {
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "ashen_hermit_reward_debug.log");
            File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
        }
        catch
        {
        }
    }
}

[HarmonyPatch(typeof(RewardsCmd))]
public static class RewardsCmdPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(RewardsCmd.OfferForRoomEnd))]
    public static void OfferForRoomEndPrefix(Player player, AbstractRoom room)
    {
        RewardFlowDebugLog.Write($"RewardsCmd.OfferForRoomEnd player={player.Character.Id.Entry} roomType={room.RoomType} room={room.GetType().Name}");
    }
}

[HarmonyPatch(typeof(RewardsSet))]
public static class RewardsSetPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(RewardsSet.WithRewardsFromRoom))]
    public static void WithRewardsFromRoomPostfix(RewardsSet __instance, AbstractRoom room)
    {
        string rewardTypes = string.Join(", ", __instance.Rewards.Select(r => r.GetType().Name));
        RewardFlowDebugLog.Write($"RewardsSet.WithRewardsFromRoom roomType={room.RoomType} rewards={__instance.Rewards.Count} [{rewardTypes}]");
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RewardsSet.Offer))]
    public static void OfferPrefix(RewardsSet __instance)
    {
        string rewardTypes = string.Join(", ", __instance.Rewards.Select(r => r.GetType().Name));
        RewardFlowDebugLog.Write($"RewardsSet.Offer start roomType={__instance.Room?.RoomType} rewards={__instance.Rewards.Count} [{rewardTypes}]");
    }
}

[HarmonyPatch(typeof(NRewardsScreen))]
public static class RewardsScreenPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(NRewardsScreen.ShowScreen))]
    public static void ShowScreenPostfix(bool isTerminal, IRunState runState)
    {
        RewardFlowDebugLog.Write($"NRewardsScreen.ShowScreen isTerminal={isTerminal} roomType={runState.CurrentRoom?.RoomType} actFloor={runState.ActFloor}");
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NRewardsScreen.SetRewards))]
    public static void SetRewardsPrefix(IEnumerable<Reward> rewards)
    {
        List<Reward> rewardList = rewards.ToList();
        string rewardTypes = string.Join(", ", rewardList.Select(r => r.GetType().Name));
        RewardFlowDebugLog.Write($"NRewardsScreen.SetRewards count={rewardList.Count} [{rewardTypes}]");
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NRewardsScreen.AfterOverlayShown))]
    public static void AfterOverlayShownPrefix()
    {
        RewardFlowDebugLog.Write("NRewardsScreen.AfterOverlayShown");
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NRewardsScreen.AfterOverlayClosed))]
    public static void AfterOverlayClosedPrefix()
    {
        RewardFlowDebugLog.Write("NRewardsScreen.AfterOverlayClosed");
    }

    [HarmonyPrefix]
    [HarmonyPatch("OnProceedButtonPressed")]
    public static void OnProceedButtonPressedPrefix()
    {
        RewardFlowDebugLog.Write("NRewardsScreen.OnProceedButtonPressed");
    }
}
