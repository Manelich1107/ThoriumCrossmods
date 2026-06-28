using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class HellRollerPro2 : ModProjectile
{
	public int time;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.light = 0.75f;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 120, false);
		((ModProjectile)this).Projectile.friendly = false;
	}

	public override void AI()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		int timeExplosion = 12 * (int)((ModProjectile)this).Projectile.ai[0] + 1;
		time++;
		if (time < timeExplosion)
		{
			((ModProjectile)this).Projectile.timeLeft = 30;
		}
		if (time == timeExplosion)
		{
			SoundStyle val = SoundID.DD2_KoboldExplosion;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.25f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.friendly = true;
			((ModProjectile)this).Projectile.alpha = 75;
			for (int k = 0; k < 16; k++)
			{
				int hellRollerDustBurst = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, (float)Main.rand.Next(-8, 10), (float)Main.rand.Next(-8, 10), 0, default(Color), 1f);
				Dust obj = Main.dust[hellRollerDustBurst];
				obj.velocity *= 4f;
				Main.dust[hellRollerDustBurst].noGravity = true;
			}
		}
		if (time >= timeExplosion)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}
}
