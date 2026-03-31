using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace AshenHermitMod.Models.Cards.Entomancer;

public sealed class EntomancerPurify : CardModel
{
	public override string PortraitPath => EntomancerArt.Portrait("entomancer_purify");

	public override string BetaPortraitPath => PortraitPath;

	public EntomancerPurify()
		: base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		foreach (PowerModel debuff in base.Owner.Creature.Powers.Where(static p => p.TypeForCurrentAmount == PowerType.Debuff).ToList())
		{
			await PowerCmd.Remove(debuff);
		}
	}

	protected override void OnUpgrade()
	{
		base.EnergyCost.UpgradeBy(-1);
	}
}
