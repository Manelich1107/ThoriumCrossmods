using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class SamsaraLotus : LotusItem<BlackLotusPro, LotusPro>
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<DivineLotus>();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.mana = 50;
		((ModItem)this).Item.damage = 20;
	}
}
