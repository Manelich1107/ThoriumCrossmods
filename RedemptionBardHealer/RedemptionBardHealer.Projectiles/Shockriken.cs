using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class Shockriken : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Items/Shockriken";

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
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override void AI()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * ((float)Math.PI / 4f) * 0.4f;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (((ModProjectile)this).Projectile.timeLeft < 120)
		{
			for (int h = 0; h < ((ModProjectile)this).Projectile.ai.Length; h++)
			{
				if (((ModProjectile)this).Projectile.localAI[h] > 0f && (((ModProjectile)this).Projectile.localAI[h] -= 1f) == 0f)
				{
					((ModProjectile)this).Projectile.ai[h] = 0f;
				}
			}
			((ModProjectile)this).Projectile.tileCollide = true;
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.32f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.98f;
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			bool shouldSync = false;
			float maxRange = 480f;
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
			shouldSync |= ((ModProjectile)this).Projectile.ai[0] > 0f;
			maxRange = 480f;
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					if (Main.npc[j].CanBeChasedBy((object)this, false) && (float)j != ((ModProjectile)this).Projectile.ai[0] - 1f && ((Entity)Main.npc[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[j]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[1] = j + 1;
					}
				}
			}
			shouldSync |= ((ModProjectile)this).Projectile.ai[1] > 0f;
			maxRange = 480f;
			if (((ModProjectile)this).Projectile.ai[2] == 0f)
			{
				for (int k = 0; k < Main.maxNPCs; k++)
				{
					if (Main.npc[k].CanBeChasedBy((object)this, false) && (float)k != ((ModProjectile)this).Projectile.ai[0] - 1f && (float)k != ((ModProjectile)this).Projectile.ai[1] - 1f && ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[k]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
						((ModProjectile)this).Projectile.ai[2] = k + 1;
					}
				}
			}
			if (shouldSync | (((ModProjectile)this).Projectile.ai[2] > 0f))
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		for (int l = 0; l < ((ModProjectile)this).Projectile.ai.Length; l++)
		{
			if (!(((ModProjectile)this).Projectile.ai[l] > 0f))
			{
				continue;
			}
			if (!((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[l] - 1]).active || ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[l] - 1]).Distance(((Entity)((ModProjectile)this).Projectile).Center) > 480f)
			{
				if (((ModProjectile)this).Projectile.localAI[l] > 0f)
				{
					((ModProjectile)this).Projectile.localAI[l] -= 1f;
				}
				else
				{
					((ModProjectile)this).Projectile.ai[l] = 0f;
				}
				continue;
			}
			if (((ModProjectile)this).Projectile.localAI[l] < 15f)
			{
				((ModProjectile)this).Projectile.localAI[l] += 1f;
			}
			Vector2 stayHere = ((Entity)((ModProjectile)this).Projectile).position;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[l] - 1]).Center;
			((ModProjectile)this).Projectile.Damage();
			((Entity)((ModProjectile)this).Projectile).position = stayHere;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity != Vector2.Zero)
		{
			if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
				return;
			}
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.96f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.rand.Next(7, 11); i++)
		{
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 182, (Vector2?)Utils.NextVector2Circular(Main.rand, 8f, 8f), 0, Color.White, ((ModProjectile)this).Projectile.scale);
			dust.position += Vector2.Normalize(dust.velocity) * Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f;
			dust.noGravity = true;
			dust.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		}
		SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		float totalMultiplier = 15f;
		for (int h = 0; h < ((ModProjectile)this).Projectile.ai.Length; h++)
		{
			if (((ModProjectile)this).Projectile.ai[h] > 0f && ((ModProjectile)this).Projectile.localAI[h] > 0f)
			{
				totalMultiplier -= ((ModProjectile)this).Projectile.localAI[h];
			}
		}
		ref StatModifier finalDamage = ref modifiers.FinalDamage;
		finalDamage *= 1f + totalMultiplier * 0.01f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min((float)(((ModProjectile)this).Projectile.timeLeft - 100), 20f) / 20f;
		if (fade < 0f)
		{
			fade = 0f;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		for (int h = 0; h < ((ModProjectile)this).Projectile.ai.Length; h++)
		{
			if (((ModProjectile)this).Projectile.ai[h] > 0f && ((ModProjectile)this).Projectile.localAI[h] > 0f)
			{
				DrawBFGLaser(h, ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[h] - 1]).Center);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteFlare", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(223, 62, 55, 0) * fade, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 146, 135, 0) * fade, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fade * 0.65f, (SpriteEffects)0, 0f);
		return false;
	}

	private void DrawBFGLaser(int which, Vector2 targetPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		Vector2 startPos = targetPos;
		Vector2 endPos = ((Entity)((ModProjectile)this).Projectile).Center;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("RedemptionBardHealer/Projectiles/RedLightning", (AssetRequestMode)2);
		float scale = ((ModProjectile)this).Projectile.localAI[which] / 15f * ((ModProjectile)this).Projectile.scale * 0.8f;
		List<Vector2> arcPoints = new List<Vector2>();
		int arcCount = (int)(Vector2.Distance(startPos, endPos) / 16f);
		for (int i = 1; i < arcCount; i++)
		{
			arcPoints.Add(Vector2.Lerp(startPos, endPos, (float)i / (float)arcCount) + Utils.RotatedBy(Vector2.Normalize(startPos - endPos), 1.5707963705062866, default(Vector2)) * Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI * 2f * (float)i / (float)arcCount * 2f + (float)Math.PI * 2f * Main.GlobalTimeWrappedHourly * 2f), default(Vector2)).X * 4f * scale);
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
}
