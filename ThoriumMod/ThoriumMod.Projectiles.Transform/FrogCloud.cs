using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Transform;

public class FrogCloud : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override void AI()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.95f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.15f;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.15f;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (target.CanBeChasedBy((object)null, false) && !target.poisoned && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 2500f)
			{
				target.AddBuff(20, 180, false);
			}
		}
	}
}
