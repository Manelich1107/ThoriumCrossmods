using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class SpineBreaker2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		fadeOutSpeed = 5;
		forwardRotation = true;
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
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha < 170 && ((ModProjectile)this).Projectile.alpha + 5 >= 170)
		{
			for (int j = 0; j < 3; j++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 17, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.025f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.025f, 170, default(Color), 1.2f);
			}
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 55, 0f, 0f, 170, default(Color), 1.1f);
		}
	}
}
