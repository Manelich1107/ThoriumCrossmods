using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace RedemptionBardHealer.Projectiles;

public class RedemptionBeam : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/WhiteBall";

	public override string GlowTexture => "Redemption/Textures/WhiteFlare";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 15;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 1200;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if ((((ModProjectile)this).Projectile.localAI[0] += 1f) >= (float)((ModProjectile)this).Projectile.oldPos.Length)
		{
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			float maxRange = float.PositiveInfinity;
			for (int i = 0; i < 255; i++)
			{
				if (i != ((ModProjectile)this).Projectile.owner && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == player.team && !Main.player[i].dead && ((Entity)Main.player[i]).active && ((Entity)Main.player[i]).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)Main.player[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[0] = i + 1;
				}
			}
			if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
			{
				return;
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		bool healingOwner = ((ModProjectile)this).Projectile.owner == (int)((ModProjectile)this).Projectile.ai[0] - 1;
		Rectangle hitbox = ((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox))
		{
			int healAmount = (int)(ModContent.GetInstance<BalanceConfig>().healing * 30f) + PlayerHelper.GetThoriumPlayer(player).healBonus;
			if (healingOwner)
			{
				healAmount /= 2;
			}
			PlayerHelper.HealLife(Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1], healAmount, Main.player[((ModProjectile)this).Projectile.owner], true, true);
			PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)120, true);
			Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1].AddBuff(ModContent.BuffType<QuickRecovery>(), healingOwner ? 60 : 180, true, false);
			PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).mostRecentHeal = healAmount;
			PlayerHelper.GetThoriumPlayer(Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).mostRecentHealer = ((ModProjectile)this).Projectile.owner;
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				if (healingOwner)
				{
					((ModProjectile)this).Projectile.ai[0] = -1f;
				}
				else
				{
					((ModProjectile)this).Projectile.ai[0] = ((ModProjectile)this).Projectile.owner + 1;
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 15)
			{
				((ModProjectile)this).Projectile.timeLeft = 15;
			}
			return;
		}
		player = Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1];
		if (!healingOwner && (!((Entity)player).active || player.dead))
		{
			((ModProjectile)this).Projectile.ai[0] = ((ModProjectile)this).Projectile.owner + 1;
			player = Main.player[((ModProjectile)this).Projectile.owner];
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Vector2.Normalize(((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.DeepPink * 1.25f;
		Color glowColor = Color.DarkMagenta * 1.25f;
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset, (Rectangle?)null, Color.Lerp(lightColor, glowColor, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * MathHelper.Lerp(1f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, size * MathHelper.Lerp(0.5f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		Vector2 val5;
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				Texture2D obj = texture;
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color val3 = Color.Lerp(lightColor, glowColor, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length) * MathHelper.Lerp(1f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length);
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[j] - ((ModProjectile)this).Projectile.oldPos[j - 1]);
				Vector2 val4 = new Vector2(2f, (float)texture.Height) * 0.5f;
				val5 = ((ModProjectile)this).Projectile.oldPos[j - 1] - ((ModProjectile)this).Projectile.oldPos[j];
				Main.EntitySpriteDraw(obj, val, val2, val3, num, val4, new Vector2(((Vector2)(ref val5)).Length(), size * MathHelper.Lerp(0.5f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		((Color)(ref lightColor)).A = 0;
		((Color)(ref glowColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Vector2 unitY = Vector2.UnitY;
		double num2 = Main.GlobalTimeWrappedHourly * (float)Math.PI;
		val5 = default(Vector2);
		float pulse = Utils.RotatedBy(unitY, num2, val5).X * size * 0.1f;
		size += pulse;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor, 0f, Utils.Size(texture) * 0.5f, size * 0.65f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) * 0.5f, size * 0.35f, (SpriteEffects)0, 0f);
		size -= pulse;
		Vector2 unitY2 = Vector2.UnitY;
		double num3 = Main.GlobalTimeWrappedHourly * (float)Math.PI;
		val5 = default(Vector2);
		pulse = Utils.RotatedBy(unitY2, num3, val5).Y * size * 0.05f;
		size += pulse;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor, (float)Math.PI / 4f, Utils.Size(texture) * 0.5f, size * 0.25f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, -(float)Math.PI / 4f, Utils.Size(texture) * 0.5f, size * 0.15f, (SpriteEffects)0, 0f);
		size -= pulse;
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteGlow", (AssetRequestMode)2);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset, (Rectangle?)null, Color.Lerp(lightColor, glowColor, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * MathHelper.Lerp(0.1f, 0.02f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, MathHelper.Lerp(1f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * size, (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("RedemptionBardHealer/Projectiles/Shockwave", (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[(int)((ModProjectile)this).Projectile.localAI[0]] + offset, (Rectangle?)null, Color.Lerp(lightColor, glowColor, ((ModProjectile)this).Projectile.localAI[0] / (float)((ModProjectile)this).Projectile.oldPos.Length), Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[(int)((ModProjectile)this).Projectile.localAI[0] - 1] - ((ModProjectile)this).Projectile.oldPos[(int)((ModProjectile)this).Projectile.localAI[0]]), Utils.Size(texture) * 0.5f, Vector2.Lerp(new Vector2(0.01f, 0.02f), new Vector2(0.04f, 0.08f), ((ModProjectile)this).Projectile.localAI[0] / (float)((ModProjectile)this).Projectile.oldPos.Length) * size, (SpriteEffects)0, 0f);
		}
		return false;
	}
}
