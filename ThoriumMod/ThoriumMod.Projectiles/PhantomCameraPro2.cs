using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PhantomCameraPro2 : ModProjectile
{
	public bool shift;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 160;
		((Entity)((ModProjectile)this).Projectile).height = 106;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 0.25f;
	}

	public override void AI()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) + (float)(((Entity)player).direction * 120);
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
	}
}
