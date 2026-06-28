using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class OmnicidePunchAttack : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 100;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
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
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 80);
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 10;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			Vector2 val2;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				Vector2 center = ((Entity)npc).Center;
				Vector2 val = new Vector2((float)(((Entity)npc).direction * 17), 11f);
				double num = npc.rotation;
				val2 = default(Vector2);
				Vector2 val3 = center - Utils.RotatedBy(val, num, val2) * npc.scale;
				Vector2 val4 = new Vector2((float)(npc.spriteDirection * -8), 20f);
				double num2 = npc.rotation + npc.localAI[0] * (float)((Entity)npc).direction;
				val2 = default(Vector2);
				Vector2 val5 = val3 + Utils.RotatedBy(val4, num2, val2) * npc.scale;
				Vector2 unitY = Vector2.UnitY;
				double num3 = npc.rotation + (npc.localAI[0] + npc.localAI[1]) * (float)((Entity)npc).direction;
				val2 = default(Vector2);
				((Entity)projectile).velocity = (val5 + Utils.RotatedBy(unitY, num3, val2) * 22f * npc.scale - ((Entity)((ModProjectile)this).Projectile).Center) * (float)((ModProjectile)this).Projectile.extraUpdates * 0.01f + ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale / (float)((ModProjectile)this).Projectile.MaxUpdates;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 1f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				Vector2 center2 = ((Entity)npc).Center;
				Vector2 val6 = new Vector2((float)(((Entity)npc).direction * -21), 11f);
				double num4 = npc.rotation;
				val2 = default(Vector2);
				Vector2 val7 = center2 - Utils.RotatedBy(val6, num4, val2) * npc.scale;
				Vector2 val8 = new Vector2((float)(npc.spriteDirection * 8), 20f);
				double num5 = npc.rotation + npc.localAI[2] * (float)((Entity)npc).direction;
				val2 = default(Vector2);
				Vector2 val9 = val7 + Utils.RotatedBy(val8, num5, val2) * npc.scale;
				Vector2 unitY2 = Vector2.UnitY;
				double num6 = npc.rotation + (npc.localAI[2] + npc.localAI[3]) * (float)((Entity)npc).direction;
				val2 = default(Vector2);
				((Entity)projectile2).velocity = (val9 + Utils.RotatedBy(unitY2, num6, val2) * 22f * npc.scale - ((Entity)((ModProjectile)this).Projectile).Center) * (float)((ModProjectile)this).Projectile.extraUpdates * 0.01f + ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale / (float)((ModProjectile)this).Projectile.MaxUpdates;
			}
			float num7 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			val2 = ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale;
			if (num7 > ((Vector2)(ref val2)).Length() * (float)((ModProjectile)this).Projectile.extraUpdates * 0.01f)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				Vector2 val10 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
				val2 = ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale;
				((Entity)projectile3).velocity = val10 * ((Vector2)(ref val2)).Length() * (float)((ModProjectile)this).Projectile.extraUpdates * 0.01f;
			}
			if (!((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			else if (npc.ai[1] >= ((npc.ai[0] == 2f) ? 55f : 110f) && ((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 1f;
			}
			else if (npc.ai[1] >= ((npc.ai[0] == 2f) ? 115f : 110f) && ((ModProjectile)this).Projectile.ai[1] == 1f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 1f;
			}
			if (((Entity)npc).active)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.timeLeft++;
			}
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 1f)
		{
			if (((ModProjectile)this).Projectile.alpha < 255)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.alpha += 3;
			}
			else
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.alpha--;
		}
		if (Utils.HasNaNs(((Entity)((ModProjectile)this).Projectile).position))
		{
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).oldPosition;
		}
		if (Utils.HasNaNs(((Entity)((ModProjectile)this).Projectile).velocity))
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		Mod FargoSouls = default(Mod);
		if (ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls) && (bool)FargoSouls.Call(new object[1] { "EternityMode" }))
		{
			ModBuff debuff = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("MarkedforDeathBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 300, true, false);
			}
			if (FargoSouls.TryFind<ModBuff>("RottingBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 240, true, false);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.35f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Color glowColor = Color.Lerp(new Color(230, 246, 155, 0), new Color(143, 230, 73, 0), (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * fade;
			if (k > 0)
			{
				for (int i = 0; i < 2; i++)
				{
					Main.EntitySpriteDraw(texture, Vector2.Lerp(((ModProjectile)this).Projectile.oldPos[k], ((ModProjectile)this).Projectile.oldPos[k - 1], (float)(1 + i) / 3f) + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale - MathHelper.Lerp((float)k, (float)(k - 1), (float)(1 + i) / 3f) * 0.01f, (SpriteEffects)0, 0f);
				}
			}
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale - (float)k * 0.01f, (SpriteEffects)0, 0f);
		}
		fade *= 9f;
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(143, 230, 73, 0) * fade, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(texture) * 0.5f, new Vector2(1f, fade * 1.5f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(143, 230, 73, 0) * fade, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f) + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(1f, fade * 1.5f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(143, 230, 73, 0) * fade, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(texture) * 0.5f, new Vector2(1f, fade * 1.5f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(143, 230, 73, 0) * fade, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f) - (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(1f, fade * 1.5f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(230, 246, 155, 0) * fade, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(texture) * 0.5f, new Vector2(0.5f, fade) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(230, 246, 155, 0) * fade, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f) - (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(0.5f, fade) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(230, 246, 155, 0) * fade, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(texture) * 0.5f, new Vector2(0.5f, fade) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(230, 246, 155, 0) * fade, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f) + (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, new Vector2(0.5f, fade) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			behindProjectiles.Add(index);
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			behindNPCs.Add(index);
		}
	}
}
