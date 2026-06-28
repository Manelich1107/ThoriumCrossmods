using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossStarScouter;

public class StarTrail : FlailItemBase
{
	public override void SafeSetDefaults()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 31;
		((ModItem)this).Item.knockBack = 5f;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 54, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StarTrailPro>();
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.UseSound = SoundID.Item15;
	}
}
