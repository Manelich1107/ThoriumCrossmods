using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class BuriedArrowFBoom : ModProjectile
{
	public bool PlaySound
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (value ? 1f : 0f);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.alpha = 50;
		((ModProjectile)this).Projectile.light = 0.3f;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 21;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(24, 180, false, false);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 20; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 127, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (PlaySound)
		{
			PlaySound = false;
			SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
