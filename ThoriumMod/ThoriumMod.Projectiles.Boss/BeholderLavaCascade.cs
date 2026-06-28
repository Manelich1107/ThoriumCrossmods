using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class BeholderLavaCascade : ModProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 600;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).AIType = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 1f;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(24, 180, false, false);
	}

	public override void AI()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = 0f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).position, 0.3f, 0.4f, 0.08f);
	}
}
