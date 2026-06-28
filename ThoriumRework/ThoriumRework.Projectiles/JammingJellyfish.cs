using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class JammingJellyfish : ModProjectile
{
	public override string Texture => "ThoriumMod/Buffs/Bubbled_Texture";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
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
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 440 && ((ModProjectile)this).Projectile.timeLeft > 180)
		{
			Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Projectile projectile = enumerator.Current;
				if (((Entity)projectile).whoAmI != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)projectile).Distance(((Entity)((ModProjectile)this).Projectile).Center) < 32f)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					((Entity)projectile2).velocity = ((Entity)projectile2).velocity - Vector2.Normalize(((Entity)projectile).Center - ((Entity)((ModProjectile)this).Projectile).Center);
					break;
				}
			}
		}
		Color val2;
		if (((ModProjectile)this).Projectile.timeLeft < 180)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.2f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.97f;
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 440 && ((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft == 180)
			{
				for (int i = 0; i < 24; i++)
				{
					Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)((float)(i / 24) * ((float)Math.PI * 2f)), default(Vector2)) * 24f - new Vector2(3f);
					val2 = default(Color);
					int num234 = Dust.NewDust(val, 1, 1, 33, 0f, 0f, 100, val2, 0.4f);
					Main.dust[num234].scale = 2f;
					Main.dust[num234].velocity = Utils.RotatedBy(Vector2.UnitY, (double)((float)(i / 24) * ((float)Math.PI * 2f)), default(Vector2));
					Main.dust[num234].noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item54, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			((Entity)((ModProjectile)this).Projectile).velocity.X += (float)Math.Sign(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center.X - ((Entity)((ModProjectile)this).Projectile).Center.X) * ((ModProjectile)this).Projectile.ai[2];
			((Entity)((ModProjectile)this).Projectile).velocity.Y += (float)Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft / 30) * ((float)Math.PI / 2f)) * 0.05f;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.95f;
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 560)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			((Entity)projectile5).velocity = ((Entity)projectile5).velocity * 0.95f;
		}
		int dir = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		((ModProjectile)this).Projectile.localAI[0] += (float)dir * 0.05f;
		((ModProjectile)this).Projectile.spriteDirection = dir;
		if (((ModProjectile)this).Projectile.timeLeft < 17)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile7 = ((ModProjectile)this).Projectile;
			projectile7.alpha -= 15;
		}
		int type = 64;
		type = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? 63 : ((((ModProjectile)this).Projectile.ai[1] != 2f) ? 64 : 103));
		Projectile projectile8 = ((ModProjectile)this).Projectile;
		if (++projectile8.frameCounter > 4)
		{
			bool shock = ((ModProjectile)this).Projectile.timeLeft < 180;
			Projectile projectile9 = ((ModProjectile)this).Projectile;
			if (++projectile9.frame > (shock ? (Main.npcFrameCount[type] - 1) : 3))
			{
				((ModProjectile)this).Projectile.frame = (shock ? 3 : 0);
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		val2 = (Color)(type switch
		{
			63 => Color.Blue, 
			103 => Color.Green, 
			_ => Color.Pink, 
		}) * ((ModProjectile)this).Projectile.Opacity;
		Lighting.AddLight(center, ((Color)(ref val2)).ToVector3());
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		int type = 64;
		type = ((((ModProjectile)this).Projectile.ai[1] == 1f) ? 63 : ((((ModProjectile)this).Projectile.ai[1] != 2f) ? 64 : 103));
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/NPC_" + type, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.npcFrameCount[type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.npcFrameCount[type]), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f, new Vector2((float)texture.Width, (float)(texture.Height / Main.npcFrameCount[type] + 4)) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.timeLeft < 180)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.localAI[0], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
