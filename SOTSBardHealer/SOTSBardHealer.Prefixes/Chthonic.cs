using SOTS;
using SOTS.Void;
using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer.Prefixes;

public class Chthonic : ModPrefix
{
	public override PrefixCategory Category => (PrefixCategory)3;

	public override float RollChance(Item item)
	{
		return 0.8f;
	}

	public override bool CanRoll(Item item)
	{
		if (item.ModItem is VoidHybrid)
		{
			return !(item.ModItem is VoidItem);
		}
		return false;
	}

	public override void Apply(Item item)
	{
		item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 1.1f;
	}

	public override void SetStats(ref float damageMult, ref float knockbackMult, ref float useTimeMult, ref float scaleMult, ref float shootSpeedMult, ref float manaMult, ref int critBonus)
	{
		damageMult += 0.24f;
		useTimeMult += 0.06f;
		knockbackMult -= 0.06f;
		((ModPrefix)this).SetStats(ref damageMult, ref knockbackMult, ref useTimeMult, ref scaleMult, ref shootSpeedMult, ref manaMult, ref critBonus);
	}

	public override void ModifyValue(ref float valueMult)
	{
		float multiplier = 1.06f;
		valueMult *= multiplier;
	}
}
