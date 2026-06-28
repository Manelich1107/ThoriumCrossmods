using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.ZRemoved;

public class PenguinWand : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 0);
		((ModItem)this).Item.UseSound = SoundID.Item16;
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PenguinWandPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}
}
