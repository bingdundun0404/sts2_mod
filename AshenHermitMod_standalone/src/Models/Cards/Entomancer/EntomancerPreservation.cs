using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerPreservation : CardModel
{
	public override string PortraitPath => EntomancerArt.Portrait("entomancer_preservation");

	public override string BetaPortraitPath => PortraitPath;

	public EntomancerPreservation()
		: base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		PowerModel? strengthPower = base.Owner.Creature.GetPower<StrengthPower>();
		int strength = Math.Max(0, strengthPower?.Amount ?? 0);
		if (strengthPower != null)
		{
			await PowerCmd.Remove(strengthPower);
		}

		if (strength > 0)
		{
			await CreatureCmd.Heal(base.Owner.Creature, strength * (base.IsUpgraded ? 4 : 3));
		}
	}
}
