using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using AshenHermitMod.Models.Characters;
using MegaCrit.Sts2.Core.Models;

namespace AshenHermitMod.Patches;

[HarmonyPatch(typeof(ModelDb))]
public static class ModelDbPatches
{
	[HarmonyPostfix]
	[HarmonyPatch("get_AllCharacters")]
	public static IEnumerable<CharacterModel> AppendAshenHermit(IEnumerable<CharacterModel> __result)
	{
		CharacterModel ashenHermit = ModelDb.GetById<CharacterModel>(ModelDb.GetId(typeof(AshenHermit)));
		return __result.Concat(new CharacterModel[1] { ashenHermit }).Distinct();
	}
}
