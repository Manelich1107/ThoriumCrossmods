using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class SteamFlutePro2 : BardProjectile
{
	public bool shift;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		fadeOutTime = 30;
	}

	public override void AI()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		Vector2 endPoint = default(Vector2);
		((Vector2)(ref endPoint))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		if (((ModProjectile)this).Projectile.localAI[0] == 0f && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(endPoint) <= 100f)
		{
			SoundEngine.PlaySound(ref SoundID.Item100, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.alpha = 75;
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
			((Entity)((ModProjectile)this).Projectile).width = 74;
			((Entity)((ModProjectile)this).Projectile).height = 70;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
			((ModProjectile)this).Projectile.extraUpdates = 0;
			((ModProjectile)this).Projectile.timeLeft = 600;
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 1f)
		{
			for (int k = 0; k < 2; k++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 125, default(Color), 2f);
				obj.velocity *= 0f;
				obj.noGravity = true;
			}
			for (int i = 0; i < 255; i++)
			{
				Player target = Main.player[i];
				if (((Entity)target).active && !target.dead && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 2500f)
				{
					target.GetThoriumPlayer().smokeScreenTimer = 600;
				}
			}
			if (((ModProjectile)this).Projectile.timeLeft > fadeOutTime)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha += ((!shift) ? 2 : (-2));
				if (((ModProjectile)this).Projectile.alpha > 175 && !shift)
				{
					shift = true;
				}
				if (((ModProjectile)this).Projectile.alpha <= 75)
				{
					shift = false;
				}
			}
		}
		else
		{
			for (int j = 0; j < 3; j++)
			{
				Dust obj2 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 125, default(Color), 1f);
				obj2.velocity *= 0f;
				obj2.noGravity = true;
			}
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 10)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 2)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
