using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Projectiles;

public class WebGunPro2 : ThoriumProjectile
{
	public int RotationDir => Utils.ToDirectionInt(((ModProjectile)this).Projectile.ai[0] == 1f);

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 78;
		((Entity)((ModProjectile)this).Projectile).height = 76;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 30;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 30, false);
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)RotationDir * 0.0075f;
	}
}
