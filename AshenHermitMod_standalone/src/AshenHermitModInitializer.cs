using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace AshenHermitMod;

[ModInitializer(nameof(Initialize))]
public static class AshenHermitModInitializer
{
	public static void Initialize()
	{
		Harmony harmony = new Harmony("ashen_hermit_mod");
		harmony.PatchAll();
	}
}
