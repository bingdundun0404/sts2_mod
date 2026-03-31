using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Unlocks;

namespace AshenHermitMod.Models.PotionPools;

public sealed class EntomancerPotionPool : PotionPoolModel
{
    public override string EnergyColorName => "ironclad";

    public override Color LabOutlineColor => StsColors.red;

    protected override IEnumerable<PotionModel> GenerateAllPotions()
    {
        return new PotionModel[6]
        {
            ModelDb.Potion<EnergyPotion>(),
            ModelDb.Potion<PoisonPotion>(),
            ModelDb.Potion<PowerPotion>(),
            ModelDb.Potion<SkillPotion>(),
            ModelDb.Potion<StrengthPotion>(),
            ModelDb.Potion<VulnerablePotion>()
        };
    }

    public override IEnumerable<PotionModel> GetUnlockedPotions(UnlockState _)
    {
        return base.AllPotions;
    }
}
