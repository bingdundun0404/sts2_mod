using System.Collections.Generic;
using HarmonyLib;
using AshenHermitMod.Models.Characters;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace AshenHermitMod.Patches;

[HarmonyPatch(typeof(TheArchitect), "get_DialogueSet")]
public static class ArchitectDialoguePatches
{
    private const string AncientLocTable = "ancients";
    private const string ArchitectEntry = "THE_ARCHITECT";

    [HarmonyPostfix]
    public static void AddEntomancerDialogue(TheArchitect __instance, AncientDialogueSet __result)
    {
        string characterEntry = ModelDb.Character<AshenHermit>().Id.Entry;
        if (__result.CharacterDialogues.ContainsKey(characterEntry))
        {
            return;
        }

        AncientDialogue[] dialogues = new AncientDialogue[1]
        {
            new AncientDialogue("", "", "")
            {
                VisitIndex = 0,
                EndAttackers = ArchitectAttackers.Both
            }
        };

        __result.CharacterDialogues[characterEntry] = dialogues;

        for (int i = 0; i < dialogues.Length; i++)
        {
            dialogues[i].PopulateLines(ArchitectEntry, characterEntry, i);
            for (int j = 0; j < dialogues[i].Lines.Count - 1; j++)
            {
                string baseKey = dialogues[i].Lines[j].LineText!.LocEntryKey;
                string nextKey = baseKey.Substring(0, baseKey.LastIndexOf('.')) + ".next";
                dialogues[i].Lines[j].NextButtonText = new LocString(AncientLocTable, nextKey);
            }
        }
    }
}
