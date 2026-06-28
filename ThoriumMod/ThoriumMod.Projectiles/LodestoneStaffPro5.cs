using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class LodestoneStaffPro5 : ThoriumProjectile
{
	public int dropValue;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 15;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float y = ((Entity)player).position.Y / 16f;
		if ((double)y < Main.worldSurface || (Main.remixWorld && (double)y > Main.rockLayer - 20.0 && y <= (float)(Main.maxTilesY - 190)))
		{
			if (player.ZoneForest)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, lightColor * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
			}
			else if (player.ZoneCorrupt)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, lightColor * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value);
			}
			else if (player.ZoneCrimson)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, lightColor * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect3", (AssetRequestMode)2).Value);
			}
			else if (player.ZoneHallow)
			{
				ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, lightColor * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect4", (AssetRequestMode)2).Value);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = new Vector2((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float y = ((Entity)player).position.Y / 16f;
		if ((double)y < Main.worldSurface || (Main.remixWorld && (double)y > Main.rockLayer - 20.0 && y <= (float)(Main.maxTilesY - 190)))
		{
			DrawTrail(texture2D, ref lightColor);
			if (player.ZoneForest)
			{
				DrawTrail(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ref lightColor);
			}
			else if (player.ZoneCorrupt)
			{
				DrawTrail(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value, ref lightColor);
			}
			else if (player.ZoneCrimson)
			{
				DrawTrail(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect3", (AssetRequestMode)2).Value, ref lightColor);
			}
			else if (player.ZoneHallow)
			{
				DrawTrail(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect4", (AssetRequestMode)2).Value, ref lightColor);
			}
		}
		return true;
		void DrawTrail(Texture2D texture, ref Color reference)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				float scaleDown = 0.15f * (float)(15 - k);
				if (scaleDown > 1f)
				{
					scaleDown = 1f;
				}
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				if (k % 3 == 0)
				{
					Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, reference * 0.25f * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, (SpriteEffects)0, 0f);
				}
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Sundered>(), 240, false);
	}

	public override void AI()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.005f;
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 1.8f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y /= 1.0065f;
		dropValue++;
		if (dropValue >= 0)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 1.05f;
			dropValue = -15;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 280 && ((ModProjectile)this).Projectile.timeLeft > 30)
		{
			((ModProjectile)this).Projectile.friendly = true;
			if (((Entity)((ModProjectile)this).Projectile).Center.Y > ((ModProjectile)this).Projectile.ai[1])
			{
				((ModProjectile)this).Projectile.tileCollide = true;
			}
		}
		if (Utils.NextBool(Main.rand, 6))
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 0, 0f, 0f, 175, default(Color), 1f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.2f;
			Main.dust[num234].noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = false;
		if (((ModProjectile)this).Projectile.timeLeft > 30)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = oldVelocity * 0.5f;
			((ModProjectile)this).Projectile.timeLeft = 30;
		}
		return false;
	}
}
