using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class VampireCape : ModProjectile
{
	public override string Texture => "ThoriumMod/NPCs/BossViscount/BiteyBaby";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft == 179)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frame += ((Entity)((ModProjectile)this).Projectile).whoAmI % Main.projFrames[((ModProjectile)this).Projectile.type];
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		if (++projectile2.frameCounter > 4)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			if (++projectile3.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)player).Center) * 8f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((Entity)player).velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
			if (((ModProjectile)this).Projectile.timeLeft == 179)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					for (int i = 0; i < 16; i++)
					{
						NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)player).Center + Utils.NextVector2CircularEdge(Main.rand, 32f, 32f), Vector2.Zero, ((ModProjectile)this).Type, 0, 0f, ((Entity)player).whoAmI, 1f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
					}
				}
				for (int j = 0; j < 12; j++)
				{
					Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), new Vector2(((Entity)player).position.X + (float)Main.rand.Next(((Entity)player).width + 1), ((Entity)player).position.Y + (float)Main.rand.Next(((Entity)player).height + 1)), ((Entity)player).velocity * 0.5f, 99, ((ModProjectile)this).Projectile.scale);
				}
				SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			}
			if (!player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()))
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 10)
		{
			((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)player).Center, ((Entity)((ModProjectile)this).Projectile).Center, (float)((ModProjectile)this).Projectile.timeLeft * 0.1f);
			if (!player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()))
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		for (int k = 0; k < Main.maxProjectiles; k++)
		{
			if (k != ((Entity)((ModProjectile)this).Projectile).whoAmI && Main.projectile[k].type == ((ModProjectile)this).Type && ((Entity)Main.projectile[k]).active && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.projectile[k]).Center) < 32f)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).velocity = ((Entity)projectile4).velocity - Vector2.Normalize(((Entity)Main.projectile[k]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
				break;
			}
		}
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		((Entity)projectile5).velocity = ((Entity)projectile5).velocity + Vector2.Normalize(((Entity)player).Center + ((Entity)player).velocity * 4f - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		float num = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)player).Center);
		Vector2 val = Utils.Size(((Entity)player).Hitbox);
		if (num > ((Vector2)(ref val)).Length() * 0.25f)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			((Entity)projectile6).velocity = ((Entity)projectile6).velocity * 0.95f;
		}
		if (Utils.HasNaNs(((Entity)((ModProjectile)this).Projectile).velocity))
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X));
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile7 = ((ModProjectile)this).Projectile;
			projectile7.alpha -= 17;
		}
		if (!player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()))
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void Kill(int timeLeft)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			for (int i = 0; i < 12; i++)
			{
				Gore.NewGore(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), new Vector2(((Entity)player).position.X + (float)Main.rand.Next(((Entity)player).width + 1), ((Entity)player).position.Y + (float)Main.rand.Next(((Entity)player).height + 1)), Vector2.Zero, 99, ((ModProjectile)this).Projectile.scale);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * 0.75f, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection >= 0), 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
