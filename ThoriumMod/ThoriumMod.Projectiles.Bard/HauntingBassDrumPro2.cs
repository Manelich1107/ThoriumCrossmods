using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class HauntingBassDrumPro2 : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 3;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 180;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			target.AddBuff(323, 120, false);
		}
		else
		{
			target.AddBuff(153, 180, false);
		}
	}

	public override void AI()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 170)
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y /= 1.0065f;
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 1.05f;
			((ModProjectile)this).Projectile.ai[1] = -15f;
		}
		int dustColor = ((!(((ModProjectile)this).Projectile.ai[0] > 0f)) ? 27 : 6);
		for (int num363 = 0; num363 < 2; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustColor, 0f, 0f, 255, default(Color), 1.5f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
	}
}
