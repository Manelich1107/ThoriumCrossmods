using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class NightmareClaw : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().rag;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				1,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				13,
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
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 70);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 17;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			int side = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1));
			if (((ModProjectile)this).Projectile.timeLeft > 30)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center + Vector2.UnitX * MathHelper.SmoothStep(320f, 16f, MathHelper.Max(0f, (float)((ModProjectile)this).Projectile.timeLeft - 90f) / 30f) * (float)side;
			}
			((Entity)((ModProjectile)this).Projectile).direction = ((((ModProjectile)this).Projectile.timeLeft < 100) ? (-side) : side);
			((ModProjectile)this).Projectile.rotation = MathHelper.Lerp((float)Math.PI / 4f * (float)(-side), 0f, MathHelper.Max(0f, (float)((ModProjectile)this).Projectile.timeLeft - 60f) / 60f);
			if (((ModProjectile)this).Projectile.timeLeft < 60 && ((ModProjectile)this).Projectile.timeLeft > 30)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).Center = ((Entity)projectile2).Center + Vector2.Normalize(((Entity)Main.player[npc.target]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * MathHelper.Lerp(4f, 0f, (float)((ModProjectile)this).Projectile.timeLeft / 60f) * MathHelper.Lerp(4f, 0f, (float)((ModProjectile)this).Projectile.timeLeft / 60f) * MathHelper.Lerp(4f, 0f, (float)((ModProjectile)this).Projectile.timeLeft / 60f) * 2f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Player player = Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			int side2 = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1));
			if (((ModProjectile)this).Projectile.timeLeft > 30)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Vector2.UnitX * MathHelper.SmoothStep(600f, 32f, MathHelper.Max(0f, (float)((ModProjectile)this).Projectile.timeLeft - 90f) / 30f) * (float)side2;
			}
			else if (((ModProjectile)this).Projectile.timeLeft == 30)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * -20f;
			}
			((Entity)((ModProjectile)this).Projectile).direction = ((((ModProjectile)this).Projectile.timeLeft < 100 && ((ModProjectile)this).Projectile.timeLeft > 30) ? (-side2) : side2);
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			Player player2 = Main.player[(int)((ModProjectile)this).Projectile.ai[1] - 1];
			int side3 = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1));
			float lerpTime = MathHelper.Max(0f, (float)((ModProjectile)this).Projectile.timeLeft - 60f) / 60f;
			if (((ModProjectile)this).Projectile.timeLeft < 30)
			{
				lerpTime = MathHelper.SmoothStep(1f, 0f, (float)(((ModProjectile)this).Projectile.timeLeft + 30) / 60f);
			}
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player2).Center + new Vector2(36f * (float)side3, 30f) * MathHelper.SmoothStep(10f, 1f, lerpTime);
			((Entity)((ModProjectile)this).Projectile).direction = -side3;
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((float)Math.PI * 3f / 4f, (float)Math.PI / 2f, lerpTime) * (float)side3;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override void Kill(int timeLeft)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			Vector2 spawnOff = Vector2.Normalize(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X, -1f));
			if (Main.netMode != 1)
			{
				for (int i = -1; i <= 1; i++)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(spawnOff, (double)((float)i * ((float)Math.PI / 4f)), default(Vector2)) * 7f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("LucidFury").Type, ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, ((ModProjectile)this).Projectile.ai[1], 0f, 0f);
				}
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				if (Main.netMode != 1)
				{
					for (int j = 0; j < 8; j++)
					{
						Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI / 4f * (float)j + (float)(((Entity)((ModProjectile)this).Projectile).direction + 1) * 0.25f * ((float)Math.PI / 4f)), default(Vector2)) * 6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("LucidPulse").Type, ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("LucidNovaBoom").Type, ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				return;
			}
			if (Main.netMode != 1)
			{
				Vector2 spawnOff2 = Vector2.Normalize(new Vector2(0f - ((Entity)((ModProjectile)this).Projectile).velocity.X, 1f));
				for (int k = -1; k <= 1; k++)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)Utils.ToRotation(spawnOff2), default(Vector2)) * 35f * (float)k, spawnOff2 * 5f, ModContent.ProjectileType<NightmareSlash>(), ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (Main.netMode != 2)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)Main.LocalPlayer).Center, Vector2.Zero, ModContent.ProjectileType<Flash>(), 0, 0f, Main.myPlayer, 5f, 0.25f, 0f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.25f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 12; j++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / ((float)j + 1f) * (float)((ModProjectile)this).Projectile.spriteDirection + (float)Math.PI / 4f * (float)i), default(Vector2)) * (float)j - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(228, 255, 228, 255), new Color(188, 109, 219, 0), (float)j / 12f) * ((float)j / 12f) * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
			}
		}
		fade *= 4f;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Black * fade, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overPlayers.Add(index);
	}

	public override bool ShouldUpdatePosition()
	{
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			return ((ModProjectile)this).Projectile.timeLeft <= 30;
		}
		return false;
	}

	public override bool? CanDamage()
	{
		return ((ModProjectile)this).Projectile.ai[0] == 1f && ((ModProjectile)this).Projectile.timeLeft <= 30;
	}
}
