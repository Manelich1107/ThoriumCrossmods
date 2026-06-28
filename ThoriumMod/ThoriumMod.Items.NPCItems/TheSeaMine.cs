using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "SeaMine" })]
public class TheSeaMine : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.knockBack = 6f;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 60, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TheSeaMinePro>();
	}
}
