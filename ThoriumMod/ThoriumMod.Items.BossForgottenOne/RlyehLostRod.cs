using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossForgottenOne;

public class RlyehLostRod : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(2291);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RlyehLostRodBobber>();
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.fishingPole = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.shootSpeed = 17f;
	}

	public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		lineOriginOffset = new Vector2(54f, -38f);
		lineColor = new Color(63, 86, 52, 100);
	}
}
