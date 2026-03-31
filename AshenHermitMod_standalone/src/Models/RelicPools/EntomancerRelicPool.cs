using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Unlocks;
using AshenHermitMod.Models.Relics;

namespace AshenHermitMod.Models.RelicPools;

public sealed class EntomancerRelicPool : RelicPoolModel
{
    public override string EnergyColorName => "ironclad";

    public override Color LabOutlineColor => StsColors.red;

    protected override IEnumerable<RelicModel> GenerateAllRelics()
    {
        return new RelicModel[8]
        {
            ModelDb.Relic<BagOfMarbles>(),
            ModelDb.Relic<BronzeScales>(),
            ModelDb.Relic<HiveHeart>(),
            ModelDb.Relic<Kunai>(),
            ModelDb.Relic<PaperKrane>(),
            ModelDb.Relic<Shuriken>(),
            ModelDb.Relic<SneckoSkull>(),
            ModelDb.Relic<TwistedFunnel>()
        };
    }

    public override IEnumerable<RelicModel> GetUnlockedRelics(UnlockState _)
    {
        return base.AllRelics;
    }
}
