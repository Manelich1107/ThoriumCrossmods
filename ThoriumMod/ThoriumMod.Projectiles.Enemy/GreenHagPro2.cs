using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class GreenHagPro2 : ThoriumProjectile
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
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		fadeOutSpeed = 5;
		forwardRotation = true;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(20, 600, true, false);
		}
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha < 170 && ((ModProjectile)this).Projectile.alpha + 5 >= 170)
		{
			for (int j = 0; j < 3; j++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 2, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.025f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.025f, 170, default(Color), 1.2f);
			}
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 44, 0f, 0f, 170, default(Color), 1.1f);
		}
	}
}
