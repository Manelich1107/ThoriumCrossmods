using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.ThrownItems;

namespace RagnarokMod.Common.GlobalItems;

public class NoNinjaEmblem : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		return item.type == ModContent.ItemType<NinjaEmblem>();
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
			thisThoriumItem.isThrower = false;
		}
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage -= 0.15f;
		ref StatModifier alldamage = ref player.GetDamage(DamageClass.Generic);
		alldamage += 0.1f;
		player.GetCritChance(DamageClass.Generic) += 2f;
	}
}
