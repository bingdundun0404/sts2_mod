using System.Collections.Generic;
using Godot;
using AshenHermitMod.Models.CardPools;
using AshenHermitMod.Models.Cards.Entomancer;
using AshenHermitMod.Models.PotionPools;
using AshenHermitMod.Models.RelicPools;
using AshenHermitMod.Models.Relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Relics;

namespace AshenHermitMod.Models.Characters;

public sealed class AshenHermit : CharacterModel
{
    public override Color NameColor => StsColors.red;

    public override CharacterGender Gender => CharacterGender.Masculine;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 75;

    public override int StartingGold => 99;

	public override CardPoolModel CardPool => ModelDb.CardPool<EntomancerCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<EntomancerRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<EntomancerPotionPool>();

	public override IEnumerable<CardModel> StartingDeck => new CardModel[10]
	{
		ModelDb.Card<EntomancerStrike>(),
		ModelDb.Card<EntomancerStrike>(),
		ModelDb.Card<EntomancerStrike>(),
		ModelDb.Card<EntomancerStrike>(),
		ModelDb.Card<EntomancerDefend>(),
		ModelDb.Card<EntomancerDefend>(),
		ModelDb.Card<EntomancerDefend>(),
		ModelDb.Card<EntomancerDefend>(),
		ModelDb.Card<EntomancerHoney>(),
		ModelDb.Card<EntomancerSpearThrow>()
	};

    public override IReadOnlyList<RelicModel> StartingRelics => new RelicModel[1] { ModelDb.Relic<HiveHeart>() };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.25f;

    public override Color EnergyLabelOutlineColor => new Color("801212FF");

    public override Color DialogueColor => new Color("590700");

    public override Color MapDrawingColor => new Color("CB282B");

    public override Color RemoteTargetingLineColor => new Color("E15847FF");

    public override Color RemoteTargetingLineOutline => new Color("801212FF");

    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override List<string> GetArchitectAttackVfx()
    {
        return new List<string>
        {
            "vfx/vfx_attack_blunt",
            "vfx/vfx_heavy_blunt",
            "vfx/vfx_attack_slash",
            "vfx/vfx_bloody_impact",
			"vfx/vfx_rock_shatter"
        };
    }
}
