using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class DivineLotus : LotusItem<LotusPro, BlackLotusPro>
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<SamsaraLotus>();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		healType = HealType.AllyAndPlayer;
		healAmount = 1;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 75;
	}
}
