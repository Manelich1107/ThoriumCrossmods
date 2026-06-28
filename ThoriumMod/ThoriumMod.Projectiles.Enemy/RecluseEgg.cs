using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Projectiles.Enemy;

public class RecluseEgg : ModProjectile
{
	private bool playSound;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.alpha = 30;
		((ModProjectile)this).Projectile.light = 0.1f;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).AIType = 24;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.6f);
			Main.dust[dust].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			NPC.NewNPC(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), (int)((Entity)((ModProjectile)this).Projectile).Center.X, (int)((Entity)((ModProjectile)this).Projectile).Center.Y - 6, ModContent.NPCType<BrownRecluseBaby>(), 0, 0f, 0f, 0f, 0f, 255);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void PostAI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!playSound)
		{
			playSound = true;
			SoundEngine.PlaySound(ref SoundID.NPCHit1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.timeLeft < 30)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 2)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
