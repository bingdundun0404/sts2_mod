using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerArrogance : CardModel
{
	protected override bool HasEnergyCostX => true;

	public override string PortraitPath => EntomancerArt.Portrait("entomancer_arrogance");

	public override string BetaPortraitPath => PortraitPath;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(0m)];

	public EntomancerArrogance()
		: base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		int energySpent = ResolveEnergyXValue();
		if (energySpent <= 0)
		{
			return;
		}

		await CreatureCmd.Damage(choiceContext, base.Owner.Creature, energySpent, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
		await PowerCmd.Apply<StrengthPower>(base.Owner.Creature, energySpent + (base.IsUpgraded ? 1 : 0), base.Owner.Creature, this);
	}
}
