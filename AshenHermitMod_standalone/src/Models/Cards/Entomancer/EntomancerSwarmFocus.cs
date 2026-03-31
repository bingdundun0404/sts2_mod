using System.Collections.Generic;
using System.Threading.Tasks;
using AshenHermitMod.Models.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerSwarmFocus : CardModel
{
	public override string PortraitPath => EntomancerArt.Portrait("entomancer_swarm_focus");

	public override string BetaPortraitPath => PortraitPath;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SwarmFocusPower>(1m)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SwarmFocusPower>()];

	public EntomancerSwarmFocus()
		: base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
		await PowerCmd.Apply<SwarmFocusPower>(base.Owner.Creature, base.DynamicVars["SwarmFocusPower"].BaseValue, base.Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars["SwarmFocusPower"].UpgradeValueBy(1m);
	}
}
