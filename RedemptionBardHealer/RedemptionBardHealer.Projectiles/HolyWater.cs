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

public class HolyWater : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/HolyBall";

	public override string GlowTexture => "Redemption/Textures/WhiteFlare";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 7;
		((Entity)((ModProjectile)this).Projectile).height = 7;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 1200;
	}

	public override void AI()
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			for (int i = 0; i < 255; i++)
			{
				Rectangle hitbox = ((Entity)Main.player[i]).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && ((Entity)Main.player[i]).active && !Main.player[i].dead && Main.player[i].statLife < Main.player[i].statLifeMax2 && Main.player[i].team == Main.player[((ModProjectile)this).Projectile.owner].team && i != ((ModProjectile)this).Projectile.owner)
				{
					int healAmount = (int)(ModContent.GetInstance<BalanceConfig>().healing * 3f) + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).healBonus;
					PlayerHelper.HealLife(Main.player[i], healAmount, Main.player[((ModProjectile)this).Projectile.owner], true, true);
					PlayerHelper.GetThoriumPlayer(Main.player[i]).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)60, true);
					Main.player[i].AddBuff(ModContent.BuffType<QuickRecovery>(), 60, true, false);
					PlayerHelper.GetThoriumPlayer(Main.player[i]).mostRecentHeal = healAmount;
					PlayerHelper.GetThoriumPlayer(Main.player[i]).mostRecentHealer = ((ModProjectile)this).Projectile.owner;
					if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						((ModProjectile)this).Projectile.ai[0] += 1f;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f && ((ModProjectile)this).Projectile.timeLeft > 10)
		{
			((ModProjectile)this).Projectile.timeLeft = 10;
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 10)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			return;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.2f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		float size = ((ModProjectile)this).Projectile.scale * MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f;
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset, (Rectangle?)null, Color.Lerp(Color.White, Color.LightGray, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) * 0.5f, size * MathHelper.Lerp(0.5f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		Vector2 val5;
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				Texture2D obj = texture;
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color val3 = Color.Lerp(Color.White, Color.LightGray, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length);
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[j] - ((ModProjectile)this).Projectile.oldPos[j - 1]);
				Vector2 val4 = new Vector2(2f, (float)texture.Height) * 0.5f;
				val5 = ((ModProjectile)this).Projectile.oldPos[j - 1] - ((ModProjectile)this).Projectile.oldPos[j];
				Main.EntitySpriteDraw(obj, val, val2, val3, num, val4, new Vector2(((Vector2)(ref val5)).Length(), size * MathHelper.Lerp(0.5f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		lightColor = Color.Gold * (MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 10f) / 10f);
		((Color)(ref lightColor)).A = 0;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		float num2 = size;
		Vector2 unitY = Vector2.UnitY;
		double num3 = Main.GlobalTimeWrappedHourly * (float)Math.PI;
		val5 = default(Vector2);
		size = num2 + Utils.RotatedBy(unitY, num3, val5).X * size * 0.1f;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) * 0.5f, size * 0.65f, (SpriteEffects)0, 0f);
		return false;
	}
}
