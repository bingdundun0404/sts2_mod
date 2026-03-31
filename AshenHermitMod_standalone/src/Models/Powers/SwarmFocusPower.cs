using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace AshenHermitMod.Models.Powers;

public sealed class SwarmFocusPower : PowerModel
{
	private sealed class Data
	{
		public bool IsTriggering;
	}

	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	protected override object InitInternalData()
	{
		return new Data();
	}

	public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
	{
		if (creature.Side == base.Owner.Side || delta >= 0m)
		{
			return;
		}

		Data data = GetInternalData<Data>();
		if (data.IsTriggering)
		{
			return;
		}

		data.IsTriggering = true;
		try
		{
			Flash();
			await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), creature, base.Amount, ValueProp.Unblockable | ValueProp.Unpowered, base.Owner, null);
		}
		finally
		{
			data.IsTriggering = false;
		}
	}
}
