using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossMini;

public class TheJuggernaut : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.crit = 16;
		((Entity)((ModItem)this).Item).width = 44;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheJuggernautPro>();
	}
}
