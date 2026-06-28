using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class HighTide : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 3;
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 70;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 360;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter += (int)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X);
		if (((ModProjectile)this).Projectile.frameCounter >= 32)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 17;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.9f;
		}
		else
		{
			if (((ModProjectile)this).Projectile.alpha > 0)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.alpha -= 17;
			}
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) < 16f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += (float)Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X) * 0.1f;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		int num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Bottom + ((Entity)((ModProjectile)this).Projectile).velocity - new Vector2(3f, (float)(3 + ((Entity)((ModProjectile)this).Projectile).direction * 15)), 1, 1, 33, 0f, 0f, 100, default(Color), 0.4f);
		Dust obj = Main.dust[num234];
		obj.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
		Main.dust[num234].velocity = new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, -5f);
		if (Utils.NextBool(Main.rand, 4))
		{
			num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 33, 0f, 0f, 100, default(Color), 0.4f);
			Dust obj2 = Main.dust[num234];
			obj2.scale *= 1.4f + (float)Main.rand.Next(10) * 0.1f;
			Dust obj3 = Main.dust[num234];
			obj3.velocity *= 0.2f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
		while (Collision.WetCollision(((Entity)((ModProjectile)this).Projectile).Bottom + ((Entity)((ModProjectile)this).Projectile).velocity * new Vector2(0f, 1f), 0, 0))
		{
			((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo hurt)
	{
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		int height = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Bottom + Vector2.UnitX * (float)((ModProjectile)this).Projectile.spriteDirection * 2f - Main.screenPosition, (Rectangle?)new Rectangle(0, height * ((ModProjectile)this).Projectile.frame, texture.Width, height), lightColor * ((ModProjectile)this).Projectile.Opacity * 0.75f, 0f, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 13 : (texture.Width - 13)), (float)(height - 9)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Color waterColor = Colors._liquidColors[0];
		if (((Color)(ref lightColor)).R > ((Color)(ref waterColor)).R)
		{
			((Color)(ref lightColor)).R = ((Color)(ref waterColor)).R;
		}
		if (((Color)(ref lightColor)).G > ((Color)(ref waterColor)).G)
		{
			((Color)(ref lightColor)).G = ((Color)(ref waterColor)).G;
		}
		if (((Color)(ref lightColor)).B > ((Color)(ref waterColor)).B)
		{
			((Color)(ref lightColor)).B = ((Color)(ref waterColor)).B;
		}
		lightColor *= ((ModProjectile)this).Projectile.Opacity * 0.75f;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		height = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Bottom - Main.screenPosition, (Rectangle?)new Rectangle(0, height * ((ModProjectile)this).Projectile.frame, texture.Width, height), lightColor, 0f, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 13 : (texture.Width - 13)), (float)(height - 9)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return oldVelocity.X != ((Entity)((ModProjectile)this).Projectile).velocity.X;
	}
}
