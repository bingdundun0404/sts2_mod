using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerConcentrate : CardModel
{
	public override string PortraitPath => EntomancerArt.Portrait("entomancer_concentrate");

	public override string BetaPortraitPath => PortraitPath;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

	public EntomancerConcentrate()
		: base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars.Cards.UpgradeValueBy(1m);
	}
}
