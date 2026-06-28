using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossQueenJellyfish;

namespace ThoriumMod.Projectiles;

public class QueensGlowstickPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.timeLeft = 1800;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).AIType = 50;
		((ModProjectile)this).DrawOffsetX = (int)(-30f + (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale) / 2;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 4;
		height = 4;
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * (0.01f * (float)((ModProjectile)this).Projectile.timeLeft);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color glowColor = QueensGlowstick.GlowColor;
		Lighting.AddLight(center, ((Color)(ref glowColor)).ToVector3());
	}
}
