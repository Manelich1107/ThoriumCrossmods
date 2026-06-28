using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class MarineCatcher : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(2291);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MarineCatcherBobber>();
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.fishingPole = 25;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.shootSpeed = 14f;
	}

	public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		lineOriginOffset = new Vector2(40f, -30f);
		lineColor = new Color(181, 179, 168, 100);
	}
}
