using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;
using ThoriumMod.Sounds;

namespace ThoriumMod.Projectiles.Boss;

public class ThunderBirdScreech : ThoriumProjectile
{
	public float NPCRotation => ((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 150;
		((Entity)((ModProjectile)this).Projectile).height = 110;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 35;
		fadeOutTime = 30;
	}

	public override void AI()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref ThoriumSounds.Grand_Screech, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				ScreenShakeSystem.AddScreenShake(new ScreenShake(24, 4f, ((Entity)((ModProjectile)this).Projectile).Center));
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		((ModProjectile)this).Projectile.rotation = NPCRotation;
		if (((ModProjectile)this).Projectile.timeLeft <= fadeOutTime)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 0.8f / (float)fadeOutTime;
		}
	}
}
