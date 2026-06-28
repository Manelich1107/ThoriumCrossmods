using System;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Projectiles;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class QueenJellyPin : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/QueenJellyfishArm";

	public override string GlowTexture => "ThoriumMod/Projectiles/QueenJellyfishArmTip";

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
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void AI()
	{
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!AccessoryEffectLoader.HasEffect<global::ThoriumRework.FargoAccessoryEffects.QueenJellyPin>(player))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			player.lifeRegen += (int)((ModProjectile)this).Projectile.ai[1];
			player.manaRegen += (int)((ModProjectile)this).Projectile.ai[1];
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
			thoriumPlayer.inspirationRegenBonus += ((ModProjectile)this).Projectile.ai[1] * 0.05f;
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[2] = 0f;
		}
		if (((ModProjectile)this).Projectile.localAI[0] != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X += ((Entity)player).position.X - ((ModProjectile)this).Projectile.localAI[0];
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.X += ((Entity)player).velocity.X;
		}
		if (((ModProjectile)this).Projectile.localAI[1] != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).position.Y += ((Entity)player).position.Y - ((ModProjectile)this).Projectile.localAI[1];
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.Y += ((Entity)player).velocity.Y;
		}
		((ModProjectile)this).Projectile.damage = DefenseStat.op_Implicit(player.statDefense + 1);
		((ModProjectile)this).Projectile.timeLeft = 2;
		Vector2 targetPos = ((((ModProjectile)this).Projectile.ai[2] > 0f) ? ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1]).Center : (((Entity)player).Center + Utils.RotatedBy(Vector2.UnitX, (double)(((ModProjectile)this).Projectile.ai[0] * ((float)Math.PI * 2f)), default(Vector2)) * 64f));
		if (((ModProjectile)this).Projectile.ai[2] > 0f && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)player).Center) > 320f)
		{
			((ModProjectile)this).Projectile.ai[2] = 0f;
		}
		if (!(((Entity)((ModProjectile)this).Projectile).Distance(targetPos) < 16f) || !(((ModProjectile)this).Projectile.ai[2] <= 0f))
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(targetPos - ((Entity)((ModProjectile)this).Projectile).Center) * 0.24f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
		}
	}

	public override void PostAI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.localAI[0] = ((Entity)player).position.X;
		((ModProjectile)this).Projectile.localAI[1] = ((Entity)player).position.Y;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		((ModProjectile)this).Projectile.ai[1] = ((ModProjectile)this).Projectile.localNPCHitCooldown + damageDone;
		((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Texture2D tipTexture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Vector2 direction = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		int numUnits = (int)(double)(((Vector2)(ref direction)).Length() / (float)texture.Width);
		if (((Vector2)(ref direction)).Length() > 0f)
		{
			Vector2 start = ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(direction) * (float)(texture.Width / 2 + texture.Width * numUnits);
			Main.EntitySpriteDraw(texture, start - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, (int)(((Vector2)(ref direction)).Length() - (float)(numUnits * texture.Width)), texture.Height), ((ModProjectile)this).Projectile.GetAlpha(Lighting.GetColor((int)(start.X / 16f), (int)(start.Y / 16f))), Utils.ToRotation(direction), Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)2, 0f);
		}
		direction = Utils.SafeNormalize(direction, ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center);
		Vector2[] electricityPos = (Vector2[])(object)new Vector2[numUnits + 1];
		for (int i = 0; i < numUnits; i++)
		{
			Vector2 drawPos = (electricityPos[i] = ((Entity)((ModProjectile)this).Projectile).Center + direction * (float)(texture.Width / 2 + texture.Width * i));
			if (i > 0)
			{
				ref Vector2 reference = ref electricityPos[i];
				reference += Utils.NextVector2Circular(Main.rand, (float)texture.Width, (float)texture.Width);
			}
			else
			{
				ref Vector2 reference2 = ref electricityPos[i];
				reference2 -= direction * (float)(tipTexture.Width - 2);
			}
			Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(Lighting.GetColor((int)(drawPos.X / 16f), (int)(drawPos.Y / 16f))), Utils.ToRotation(-direction), Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		electricityPos[numUnits] = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center;
		Main.EntitySpriteDraw(tipTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(lightColor), Utils.ToRotation(-direction), Utils.Size(tipTexture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			lightColor = new Color(183, 247, 255, 0);
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/QueenJellyPin", (AssetRequestMode)2);
			for (int k = 0; k < electricityPos.Length; k++)
			{
				Main.EntitySpriteDraw(texture, electricityPos[k] - Main.screenPosition, (Rectangle?)null, lightColor * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length), 0f, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 0.5f, (SpriteEffects)0, 0f);
			}
			for (int j = 0; j < electricityPos.Length - 1; j++)
			{
				if (!Utils.HasNaNs(electricityPos[j]) && !Utils.HasNaNs(electricityPos[j + 1]) && electricityPos[j] != Vector2.Zero && electricityPos[j + 1] != Vector2.Zero)
				{
					Main.EntitySpriteDraw(texture, Vector2.Lerp(electricityPos[j], electricityPos[j + 1], 0.5f) - Main.screenPosition, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), lightColor, Utils.ToRotation(electricityPos[j] - electricityPos[j + 1]), new Vector2(1f, (float)texture.Height) / 2f, new Vector2(Vector2.Distance(electricityPos[j], electricityPos[j + 1]), ((ModProjectile)this).Projectile.scale * 0.5f), (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
