using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class SteamFlailPro : FlailProBase
{
	public int timer;

	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(18, 18f, 20f, 25f));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
	}

	public override bool SafePreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * 0.4f, 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, (SpriteEffects)1, 0f);
		return true;
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		if (base.State == AIState.Dropping)
		{
			timer++;
			if (timer >= 30)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.rotation += 0.2f;
				if (((ModProjectile)this).Projectile.soundDelay == 0)
				{
					SoundStyle val = SoundID.Item22;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					((ModProjectile)this).Projectile.soundDelay = 40;
				}
				int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 57, 0f, 0f, 255, default(Color), 1.15f);
				Main.dust[d].noGravity = true;
				Dust obj = Main.dust[d];
				obj.velocity *= 0.75f;
				int dX = Main.rand.Next(-105, 106);
				int dY = Main.rand.Next(-105, 106);
				Main.dust[d].position.X += dX;
				Main.dust[d].position.Y += dY;
				Main.dust[d].velocity.X = (0f - (float)dX) * 0.075f;
				Main.dust[d].velocity.Y = (0f - (float)dY) * 0.075f;
				for (int u = 0; u < Main.maxNPCs; u++)
				{
					NPC target = Main.npc[u];
					if (target.CanBeChasedBy((object)null, false) && target.CanBeMoved() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 10000f)
					{
						float num3 = 8f;
						Vector2 vector = ((Entity)target).Center;
						float num4 = ((Entity)((ModProjectile)this).Projectile).Center.X - vector.X;
						float num5 = ((Entity)((ModProjectile)this).Projectile).Center.Y - vector.Y;
						float num6 = (float)Math.Sqrt(num4 * num4 + num5 * num5);
						if (num6 > 0f)
						{
							num6 = num3 / num6;
						}
						num4 *= num6;
						num5 *= num6;
						int num7 = 5;
						((Entity)target).velocity.X = (((Entity)target).velocity.X * (float)(num7 - 1) + num4) / (float)num7;
						((Entity)target).velocity.Y = (((Entity)target).velocity.Y * (float)(num7 - 1) + num5) / (float)num7;
					}
				}
			}
		}
		else
		{
			timer = 0;
		}
		if (Utils.NextBool(Main.rand, doFastThrowDust ? 1 : 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 175, default(Color), 1.5f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
