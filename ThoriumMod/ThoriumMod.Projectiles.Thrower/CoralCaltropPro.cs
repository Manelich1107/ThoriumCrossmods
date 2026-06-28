using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Thrower;

public class CoralCaltropPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 900;
		fadeOutTime = 20;
		fadeOutSpeed = 5;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 5))
		{
			target.AddBuff(ModContent.BuffType<Gouge>(), 30, false);
		}
	}

	public override void AI()
	{
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 8f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.5f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.95f;
		int numSteps = 8;
		int step = 10;
		if (((ModProjectile)this).Projectile.timeLeft >= spawnedTimeLeft - numSteps && ((ModProjectile)this).Projectile.alpha < numSteps * step)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += step;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 23, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 100, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}
}
