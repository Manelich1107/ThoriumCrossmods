using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RedemptionBardHealer.Items;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RedemptionBardHealer.Projectiles;

public class HalfLife : ScythePro
{
	private bool shouldSpin;

	public override string Texture => "RedemptionBardHealer/Items/HalfLife";

	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 70;
		((Entity)((ModProjectile)this).Projectile).height = 96;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override bool PreAI()
	{
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
		float swingTime = 0f;
		float swingDelta = 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.scale = player.GetAdjustedItemScale(player.HeldItem);
		if (((ModProjectile)this).Projectile.ai[1] <= 0f || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return false;
		}
		((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
		player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
		player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		}
		float swing = 0f;
		float armSwing = 0f;
		if (((Entity)((ModProjectile)this).Projectile).direction == -1)
		{
			if (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] > 0.75f)
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					if (player.HeldItem.ModItem is global::RedemptionBardHealer.Items.HalfLife hl)
					{
						shouldSpin = hl.spin >= 3;
					}
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] - 0.75f) * 4f;
				swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(MathHelper.SmoothStep(135f, 80f, swingTime) * (float)((Entity)player).direction);
				armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.Lerp((float)Math.PI / 2f, (float)Math.PI / 4f, swingTime) * (float)((Entity)player).direction;
			}
			else if (shouldSpin)
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingDelta = (((ModProjectile)this).Projectile.ai[1] + 1f) / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				swingDelta = MathHelper.SmoothStep(0f, 1f, swingDelta);
				swingDelta = Math.Abs(swingTime + (float)Math.PI - (swingDelta + (float)Math.PI));
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(495f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), 7.853982f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			else
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingDelta = (((ModProjectile)this).Projectile.ai[1] + 1f) / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				for (int e = 0; e < 4; e++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
					swingDelta = MathHelper.SmoothStep(0f, 1f, swingDelta);
				}
				swingDelta = Math.Abs(swingTime + (float)Math.PI - (swingDelta + (float)Math.PI));
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(135f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] > 0.75f)
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					if (player.HeldItem.ModItem is global::RedemptionBardHealer.Items.HalfLife hl2)
					{
						shouldSpin = hl2.spin >= 3;
					}
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] - 0.75f) * 4f;
				swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.ToRadians(MathHelper.SmoothStep(135f, 80f, swingTime) * (float)((Entity)player).direction);
				armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.Lerp((float)Math.PI / 2f, (float)Math.PI / 4f, swingTime) * (float)((Entity)player).direction;
			}
			else if (shouldSpin)
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingDelta = (((ModProjectile)this).Projectile.ai[1] + 1f) / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				swingDelta = MathHelper.SmoothStep(0f, 1f, swingDelta);
				swingDelta = Math.Abs(swingTime + (float)Math.PI - (swingDelta + (float)Math.PI));
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)((Entity)player).direction, MathHelper.ToRadians(495f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, 7.853982f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			else
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				swingDelta = (((ModProjectile)this).Projectile.ai[1] + 1f) / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				for (int i = 0; i < 4; i++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
					swingDelta = MathHelper.SmoothStep(0f, 1f, swingDelta);
				}
				swingDelta = Math.Abs(swingTime + (float)Math.PI - (swingDelta + (float)Math.PI));
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		}
		if (((ModProjectile)this).Projectile.localAI[2] == 0f && ((ModProjectile)this).Projectile.ai[1] < ((ModProjectile)this).Projectile.ai[0] * 0.5f)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				if (shouldSpin)
				{
					for (int j = 0; j < 18; j++)
					{
						Vector2 shootDir = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI * 2f * (float)j / 18f), default(Vector2));
						int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + shootDir * (float)((Entity)((ModProjectile)this).Projectile).height * 0.6f, shootDir * Utils.NextFloat(Main.rand, 4f, 8f), ModContent.ProjectileType<HalfLifeRadiation>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 1f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				else
				{
					for (int k = -3; k <= 3; k++)
					{
						int p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 16f * (float)k), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).height * 0.6f + Utils.NextVector2CircularEdge(Main.rand, (float)k, (float)k) * 2f, Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 8f) - (float)Math.PI / 16f + (float)Math.PI / 16f * (float)k), default(Vector2)) * Utils.NextFloat(Main.rand, 4f, 8f), ModContent.ProjectileType<HalfLifeRadiation>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localAI[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 51;
		}
		player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		((ModProjectile)this).Projectile.rotation = swing;
		if (swingDelta > 0f)
		{
			for (int l = 0; l < (int)MathHelper.ToDegrees(swingDelta); l++)
			{
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 12f, 12f) * ((ModProjectile)this).Projectile.scale - Utils.RotatedBy(new Vector2(14f, 80f), (double)(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians((float)(l + 1)) * 2f + (float)Math.PI / 2f * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).direction * ((ModProjectile)this).Projectile.scale, 89, (Vector2?)Vector2.Zero, 0, new Color(250, 250, 250, 0), ((ModProjectile)this).Projectile.scale);
				obj.velocity -= Utils.RotatedBy(Vector2.UnitY, (double)(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians((float)l) * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * (float)Main.rand.Next(60, 91) * ((l % 2 == 0) ? (-0.02f) : 0.02f);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.8f, 1.2f) * ((ModProjectile)this).Projectile.scale;
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		return false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			target.AddBuff(mor.Find<ModBuff>("RadiationDebuff").Type, 300, false);
		}
		target.AddBuff(20, 300, false);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)((Entity)((ModProjectile)this).Projectile).height * ((ModProjectile)this).Projectile.scale, (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 0.5f, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		Vector2 lighting = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)((Entity)((ModProjectile)this).Projectile).height * ((ModProjectile)this).Projectile.scale * 0.5f;
		lightColor = Lighting.GetColor((int)lighting.X / 16, (int)lighting.Y / 16) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 14), (float)(texture.Height - 22)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		lightColor = new Color(250, 250, 250, 0) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 14), (float)(texture.Height - 22)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		if (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] < 0.75f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			float swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
			if (shouldSpin)
			{
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
			}
			else
			{
				for (int e = 0; e < 4; e++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				}
			}
			swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y - 0.4f;
			if (swingTime < 0f)
			{
				swingTime = 0f;
			}
			SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection > 0) ? 2 : 0);
			spriteEffects = (SpriteEffects)(spriteEffects | 1);
			texture = (Texture2D)ModContent.Request<Texture2D>("RedemptionBardHealer/Projectiles/Slash", (AssetRequestMode)2);
			lightColor = Color.Lerp(new Color(32, 158, 88, 0), new Color(54, 193, 59, 0), swingTime);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.3f, spriteEffects, 0f);
		}
		lightColor = new Color(32, 158, 88, 0) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteFlare", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(48f * (float)((ModProjectile)this).Projectile.spriteDirection, -68f), (double)(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f) + (float)Math.PI / 2f), default(Vector2)) * ((ModProjectile)this).Projectile.scale - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.8f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(shouldSpin);
		writer.Write(((Entity)((ModProjectile)this).Projectile).direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		shouldSpin = reader.ReadBoolean();
		((Entity)((ModProjectile)this).Projectile).direction = reader.ReadInt32();
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[1] < ((ModProjectile)this).Projectile.ai[0] * 0.6f) || !(((ModProjectile)this).Projectile.ai[1] > ((ModProjectile)this).Projectile.ai[0] * 0.1f))
		{
			return false;
		}
		return null;
	}
}
