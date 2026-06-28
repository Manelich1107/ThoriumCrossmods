using System;
using CalamityMod;
using CalamityMod.World;
using RagnarokMod.Items.RevItems;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalItems;

public static class AddRevAccessories
{
	public static void AddBatDroppings(this ILoot loot)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		LeadingConditionRule lcr = new LeadingConditionRule(DropHelper.If((Func<bool>)(() => CalamityWorld.revenge)));
		DropHelper.Add(lcr, (IItemDropRule)new CommonDrop(ModContent.ItemType<GoldenBatDroppings>(), 10, 1, 1, 1), false);
		loot.Add((IItemDropRule)(object)lcr);
	}
}
