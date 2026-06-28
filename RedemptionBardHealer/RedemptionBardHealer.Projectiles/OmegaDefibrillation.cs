using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace RedemptionBardHealer.Projectiles;

public class OmegaDefibrillation : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/RedLightning";

	public override string GlowTexture => "Redemption/Textures/WhiteFlare";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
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
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			if (player.compositeFrontArm.enabled || player.itemAnimation > 1)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.ToRotationVector2(player.itemRotation) * (float)((Entity)player).direction * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
			Vector2 size;
			if (player.compositeFrontArm.enabled)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				Vector2 frontHandPosition = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
				Vector2 val = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
				size = ((Entity)player.HeldItem).Size;
				((Entity)projectile).Center = frontHandPosition + val * (((Vector2)(ref size)).Length() - 10f);
			}
			else
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				Vector2 mountedCenter = player.MountedCenter;
				Vector2 val2 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
				size = ((Entity)player.HeldItem).Size;
				((Entity)projectile2).Center = mountedCenter + val2 * ((Vector2)(ref size)).Length();
			}
			float maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i].CanBeChasedBy((object)this, false) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[0] = i + 1;
					}
				}
			}
			maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				for (int j = 0; j < 255; j++)
				{
					if (j != ((ModProjectile)this).Projectile.owner && ((Entity)Main.player[j]).active && Main.player[j].team == player.team && ((Entity)Main.player[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.player[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[0] = j + 1 + Main.maxNPCs;
					}
				}
			}
			maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				for (int k = 0; k < Main.maxNPCs; k++)
				{
					if (Main.npc[k].CanBeChasedBy((object)this, false) && (float)k != ((ModProjectile)this).Projectile.ai[0] - 1f && ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[1] = k + 1;
					}
				}
			}
			maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				for (int l = 0; l < 255; l++)
				{
					if (l != ((ModProjectile)this).Projectile.owner && ((Entity)Main.player[l]).active && Main.player[l].team == player.team && (float)l != ((ModProjectile)this).Projectile.ai[0] - 1f - (float)Main.maxNPCs && ((Entity)Main.player[l]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.player[l]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[1] = l + 1 + Main.maxNPCs;
					}
				}
			}
			maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[2] == 0f)
			{
				for (int m = 0; m < Main.maxNPCs; m++)
				{
					if (Main.npc[m].CanBeChasedBy((object)this, false) && (float)m != ((ModProjectile)this).Projectile.ai[0] - 1f && (float)m != ((ModProjectile)this).Projectile.ai[1] - 1f && ((Entity)Main.npc[m]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[m]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[2] = m + 1;
					}
				}
			}
			maxRange = 1600f;
			if (((ModProjectile)this).Projectile.ai[2] == 0f)
			{
				for (int n = 0; n < 255; n++)
				{
					if (n != ((ModProjectile)this).Projectile.owner && ((Entity)Main.player[n]).active && Main.player[n].team == player.team && (float)n != ((ModProjectile)this).Projectile.ai[0] - 1f - (float)Main.maxNPCs && (float)n != ((ModProjectile)this).Projectile.ai[1] - 1f - (float)Main.maxNPCs && ((Entity)Main.player[n]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.player[n]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[2] = n + 1 + Main.maxNPCs;
					}
				}
			}
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		for (int num = 0; num < ((ModProjectile)this).Projectile.ai.Length; num++)
		{
			if (!(((ModProjectile)this).Projectile.ai[num] > 0f))
			{
				continue;
			}
			bool num2;
			if (!(((ModProjectile)this).Projectile.ai[num] > (float)Main.maxNPCs))
			{
				num2 = !((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[num] - 1]).active;
			}
			else
			{
				if (!((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[num] - 1 - Main.maxNPCs]).active)
				{
					goto IL_064d;
				}
				num2 = Main.player[(int)((ModProjectile)this).Projectile.ai[num] - 1 - Main.maxNPCs].dead;
			}
			if (!num2)
			{
				if (((ModProjectile)this).Projectile.ai[num] <= (float)Main.maxNPCs)
				{
					Vector2 stayHere = ((Entity)((ModProjectile)this).Projectile).position;
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[num] - 1]).Center;
					((ModProjectile)this).Projectile.Damage();
					((Entity)((ModProjectile)this).Projectile).position = stayHere;
				}
				else if (((ModProjectile)this).Projectile.timeLeft == 10)
				{
					Player obj = Main.player[(int)((ModProjectile)this).Projectile.ai[num] - 1 - Main.maxNPCs];
					int healAmount = (int)(ModContent.GetInstance<BalanceConfig>().healing * 10f) + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).healBonus;
					PlayerHelper.HealLife(obj, healAmount, (Player)null, true, true);
					PlayerHelper.GetThoriumPlayer(obj).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)120, true);
					obj.AddBuff(ModContent.BuffType<QuickRecovery>(), 120, true, false);
					PlayerHelper.GetThoriumPlayer(obj).mostRecentHeal = healAmount;
					PlayerHelper.GetThoriumPlayer(obj).mostRecentHealer = ((ModProjectile)this).Projectile.owner;
					EnergyPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<EnergyPlayer>();
					modPlayer.statEnergy++;
				}
				continue;
			}
			goto IL_064d;
			IL_064d:
			((ModProjectile)this).Projectile.ai[num] = 0f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			EnergyPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy++;
		}
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			target.AddBuff(mor.Find<ModBuff>("ShockDebuff").Type, 300, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		for (int h = 0; h < ((ModProjectile)this).Projectile.ai.Length; h++)
		{
			if (((ModProjectile)this).Projectile.ai[h] > 0f)
			{
				DrawBFGLaser((((ModProjectile)this).Projectile.ai[h] > (float)Main.maxNPCs) ? ((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[h] - 1 - Main.maxNPCs]).Center : ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[h] - 1]).Center);
			}
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(223, 62, 55, 0), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 146, 135, 0), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.65f, (SpriteEffects)0, 0f);
		return false;
	}

	private void DrawBFGLaser(Vector2 targetPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		Vector2 startPos = targetPos;
		Vector2 endPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 30f), default(Vector2)).Y * ((ModProjectile)this).Projectile.scale * 0.65f;
		List<Vector2> arcPoints = new List<Vector2>();
		int arcCount = (int)(Vector2.Distance(startPos, endPos) / 8f);
		for (int i = 1; i < arcCount; i++)
		{
			arcPoints.Add(Vector2.Lerp(startPos, endPos, (float)i / (float)arcCount) + Utils.RotatedBy(Vector2.Normalize(startPos - endPos), 1.5707963705062866, default(Vector2)) * Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f * (float)i / (float)arcCount * 2f + (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly * 2f), default(Vector2)).X * 7f * scale + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * (float)i / (float)arcCount), default(Vector2)).Y * Vector2.Distance(startPos, endPos) / 3f);
		}
		Color lightColor = Color.White;
		for (int j = 0; j < arcPoints.Count; j++)
		{
			if (j > 0)
			{
				startPos = arcPoints[j - 1];
			}
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, endPos - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, scale, (SpriteEffects)0, 0f);
		startPos = targetPos;
		for (int k = 0; k < arcPoints.Count; k++)
		{
			if (k > 0)
			{
				startPos = arcPoints[k - 1];
			}
			endPos = ((k >= arcPoints.Count - 1) ? ((Entity)((ModProjectile)this).Projectile).Center : arcPoints[k]);
			Main.EntitySpriteDraw(texture, startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / 2 - 1, texture.Width, 1), lightColor, Utils.ToRotation(startPos - endPos) + (float)Math.PI / 2f, new Vector2((float)texture.Width / 2f, 0f), new Vector2(scale, Vector2.Distance(startPos, endPos)), (SpriteEffects)0, 0f);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
