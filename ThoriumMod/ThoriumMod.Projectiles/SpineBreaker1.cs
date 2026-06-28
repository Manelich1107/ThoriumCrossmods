using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class SpineBreaker1 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).AIType = 14;
		fadeOutSpeed = 5;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 12;
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(ModContent.BuffType<Singed>(), 60, false);
		}
	}

	public override void AI()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 0f)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ModContent.ProjectileType<SpineBreaker2>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				((ModProjectile)this).Projectile.ai[1] = -2f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.01f, ModContent.ProjectileType<SpineBreaker1Dummy>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
