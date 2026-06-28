using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Misc;

public class SpringHook : ModItem
{
	public override void SetDefaults()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SpringHookPro>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.useStyle = 0;
		((ModItem)this).Item.useAnimation = 0;
		((ModItem)this).Item.useTime = 0;
	}
}
