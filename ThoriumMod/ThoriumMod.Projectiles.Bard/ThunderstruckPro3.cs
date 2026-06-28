using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ThunderstruckPro3 : BardProjectile
{
	public int auraRadius = 816;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
		((ModProjectile)this).DrawOriginOffsetY = 4;
		fadeOutTime = 30;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().itemThunderstruckTimer <= 0)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value);
		}
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * (0.25f * ((ModProjectile)this).Projectile.Opacity), 0f, new Vector2(204f, 204f), 2f, (SpriteEffects)0, 0f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < (float)(auraRadius / 2 * (auraRadius / 2)))
			{
				DrawChain(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)target).Center, ((ModProjectile)this).Texture + "_Chain");
			}
		}
		return true;
	}

	private void DrawChain(Vector2 startPoint, Vector2 endPoint, string chainPath)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(chainPath, (AssetRequestMode)2).Value;
		Rectangle? sourceRectangle = null;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		float num1 = texture.Height;
		Vector2 vector2_4 = endPoint - startPoint;
		float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
		bool flag = true;
		if (float.IsNaN(startPoint.X) && float.IsNaN(startPoint.Y))
		{
			flag = false;
		}
		if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
		{
			flag = false;
		}
		while (flag)
		{
			if ((double)((Vector2)(ref vector2_4)).Length() < (double)num1 + 1.0)
			{
				flag = false;
				continue;
			}
			Vector2 vector2_5 = vector2_4;
			((Vector2)(ref vector2_5)).Normalize();
			startPoint += vector2_5 * num1;
			vector2_4 = endPoint - startPoint;
			SpriteEffects effects = (SpriteEffects)((((ModProjectile)this).Projectile.frame != 0) ? 1 : 0);
			Main.EntitySpriteDraw(texture, startPoint - Main.screenPosition, sourceRectangle, new Color(255, 255, 255, 0) * (0.2f * ((ModProjectile)this).Projectile.Opacity), rotation, origin, 1f, effects, 0f);
		}
	}

	public override void AI()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.9f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 2.5f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
		if (thoriumPlayer.itemThunderstruckTimer == 1)
		{
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
		bool inRadius = false;
		float radiusSQ = auraRadius * auraRadius / 4;
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < radiusSQ)
			{
				target.AddBuff(ModContent.BuffType<AmpedUp>(), 10, true, false);
				inRadius = true;
			}
		}
		if (inRadius)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 40f)
			{
				if (Main.netMode != 2)
				{
					Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(5f, 0f), new Vector2((float)Main.rand.Next(-3, 4), -3f), ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f);
				}
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 10)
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
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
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
}
