using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace AshenHermitMod.Models.Powers;

public sealed class HumanBeehivePower : PowerModel
{
	private sealed class Data
	{
		public int HitsTaken;

		public bool ReadyForExtraTurn;
	}

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	protected override object InitInternalData()
	{
		return new Data();
	}

	public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
	{
		if (target != base.Owner || result.WasFullyBlocked || result.UnblockedDamage <= 0)
		{
			return;
		}

		Data data = GetInternalData<Data>();
		if (data.ReadyForExtraTurn)
		{
			return;
		}

		data.HitsTaken++;
		if (data.HitsTaken >= Amount)
		{
			Flash();
			data.ReadyForExtraTurn = true;
		}
	}

	public override bool ShouldTakeExtraTurn(Player player)
	{
		Data data = GetInternalData<Data>();
		return data.ReadyForExtraTurn && player == base.Owner.Player;
	}

	public override async Task AfterTakingExtraTurn(Player player)
	{
		if (player != base.Owner.Player)
		{
			return;
		}

		Flash();
		await PowerCmd.Remove(this);
	}
}
