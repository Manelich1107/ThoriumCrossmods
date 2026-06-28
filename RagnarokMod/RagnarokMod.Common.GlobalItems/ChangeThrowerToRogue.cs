using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RagnarokMod.Common.GlobalItems;

public class ChangeThrowerToRogue : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		return getThoriumItem(item)?.isThrower ?? false;
	}

	public ThoriumItem getThoriumItem(Item item)
	{
		ModItem modItem = item.ModItem;
		ThoriumItem thoriumItem = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if (thoriumItem != null)
		{
			return thoriumItem;
		}
		return null;
	}

	public override void SetDefaults(Item item)
	{
		ThoriumItem thisThoriumItem = getThoriumItem(item);
		if (thisThoriumItem != null)
		{
			item.DamageType = (DamageClass)(object)ModContent.GetInstance<ThoriumRogueClass>();
			thisThoriumItem.isThrower = false;
		}
	}
}
