using System.Collections.Generic;
using Godot;
using AshenHermitMod.Models.Cards.Entomancer;
using MegaCrit.Sts2.Core.Models;

namespace AshenHermitMod.Models.CardPools;

public sealed class EntomancerCardPool : CardPoolModel
{
	public override string Title => "entomancer";

	public override string EnergyColorName => "ironclad";

	public override string CardFrameMaterialPath => "card_frame_red";

	public override Color DeckEntryCardColor => new Color("D3A521");

	public override Color EnergyOutlineColor => new Color("4C3500");

	public override bool IsColorless => false;

	protected override CardModel[] GenerateAllCards()
	{
		return
		[
			ModelDb.Card<EntomancerStrike>(),
			ModelDb.Card<EntomancerDefend>(),
			ModelDb.Card<EntomancerSwarmStrike>(),
			ModelDb.Card<EntomancerHiveStrike>(),
			ModelDb.Card<EntomancerPoisonSting>(),
			ModelDb.Card<EntomancerSpearThrow>(),
			ModelDb.Card<EntomancerHiveGuard>(),
			ModelDb.Card<EntomancerConcentrate>(),
			ModelDb.Card<EntomancerHoney>(),
			ModelDb.Card<EntomancerGather>(),
			ModelDb.Card<EntomancerDazingStrike>(),
			ModelDb.Card<EntomancerSacrificePawn>(),
			ModelDb.Card<EntomancerHiveGrowth>(),
			ModelDb.Card<EntomancerArrogance>(),
			ModelDb.Card<Adaptation>(),
			ModelDb.Card<EntomancerUnleashTheHive>(),
			ModelDb.Card<EntomancerPreservation>(),
			ModelDb.Card<EntomancerPurify>(),
			ModelDb.Card<HumanBeehive>(),
			ModelDb.Card<EntomancerSwarmFocus>()
		];
	}
}
