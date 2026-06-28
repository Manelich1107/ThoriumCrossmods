using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "WhirlPool" })]
public class TheWhirlpool : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.Yoyo[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(3317);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheWhirlpoolPro>();
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.damage = 74;
		((ModItem)this).Item.knockBack = 4.5f;
	}
}
