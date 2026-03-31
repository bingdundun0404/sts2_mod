using System.Collections.Generic;
using System.Threading.Tasks;
using AshenHermitMod.Models.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerHiveGrowth : CardModel
{
	public override bool GainsBlock => true;

	public override string PortraitPath => EntomancerArt.Portrait("entomancer_hive_growth");

	public override string BetaPortraitPath => PortraitPath;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10m, ValueProp.Move)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<HiveGrowthPower>()];

	public EntomancerHiveGrowth()
		: base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (base.IsUpgraded)
		{
			await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
		}

		await PowerCmd.Apply<HiveGrowthPower>(base.Owner.Creature, 2m, base.Owner.Creature, this);
	}
}
