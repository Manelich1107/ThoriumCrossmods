using System;
using System.IO;
using CalamityBardHealer.Items;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class CherubimOmega : ScythePro
{
	private bool shouldSpin;

	public override string Texture => "CalamityBardHealer/Items/CherubimOmega";

	public override void SafeSetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 116;
		((Entity)((ModProjectile)this).Projectile).height = 122;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 4;
		((ModProjectile)this).Projectile.ArmorPenetration = 100;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.ArmorPenetration = 75;
	}

	public override bool PreAI()
	{
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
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
					if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.CherubimOmega co)
					{
						shouldSpin = co.spin >= 3;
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
					if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.CherubimOmega co2)
					{
						shouldSpin = co2.spin >= 3;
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
		if (((ModProjectile)this).Projectile.localAI[2] == 0f && ((ModProjectile)this).Projectile.ai[1] <= ((ModProjectile)this).Projectile.ai[0] * 0.5f)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				if (!shouldSpin)
				{
					Vector2 shootDir = Utils.RotatedBy(Vector2.Normalize(Main.MouseWorld - player.MountedCenter), (double)((float)Math.PI / 4f * (float)((Entity)((ModProjectile)this).Projectile).direction + (float)Main.rand.Next(-10, 11) * ((float)Math.PI / 4f) * 0.02f), default(Vector2));
					int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), Main.MouseWorld - shootDir * 480f, shootDir * 16f, ModContent.ProjectileType<CherubimSlash>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
					p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), Main.MouseWorld - shootDir * 480f, shootDir * 32f, ModContent.ProjectileType<CherubimRift>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				else
				{
					for (int j = -1; j <= 1; j++)
					{
						if (j != 0)
						{
							Vector2 shootDir2 = Utils.RotatedBy(Vector2.Normalize(Main.MouseWorld - player.MountedCenter), (double)((float)Math.PI / 4f * (float)j + (float)Main.rand.Next(-10, 11) * ((float)Math.PI / 4f) * 0.02f), default(Vector2));
							int p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), Main.MouseWorld - shootDir2 * 480f, shootDir2 * 16f, ModContent.ProjectileType<CherubimSlash>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
							p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), Main.MouseWorld - shootDir2 * 480f, shootDir2 * 32f, ModContent.ProjectileType<CherubimRift>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localAI[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha -= 17;
		}
		player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		((ModProjectile)this).Projectile.rotation = swing;
		if (swingDelta > 0f)
		{
			for (int k = 0; k < (int)MathHelper.ToDegrees(swingDelta); k++)
			{
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 20f, 20f) * ((ModProjectile)this).Projectile.scale + Utils.RotatedBy(new Vector2(84f, 40f * (float)(-((Entity)((ModProjectile)this).Projectile).direction)), (double)(((ModProjectile)this).Projectile.rotation - (MathHelper.ToRadians((float)(k + 1)) * 2f + ((float)((Entity)player).direction - 1f) * 0.5f * ((float)Math.PI / 4f)) * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * ((ModProjectile)this).Projectile.scale, 6, (Vector2?)Vector2.Zero, 0, Color.White, ((ModProjectile)this).Projectile.scale);
				obj.velocity -= Utils.RotatedBy(Vector2.UnitY, (double)(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians((float)k) * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * (float)Main.rand.Next(60, 91) * ((k % 2 == 0) ? (-0.05f) : 0.05f);
				obj.noGravity = true;
				obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		Color dustColor = Main.hslToRgb(Math.Abs(((ModProjectile)this).Projectile.rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue);
		Color dustColor2 = Main.hslToRgb(Math.Abs(Utils.ToRotation(Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - (float)Math.PI)) / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue);
		for (int i = 0; i < 10; i++)
		{
			float rot = MathHelper.ToRadians(MathHelper.ToRadians(36f) * (float)i);
			Vector2 val = Utils.RotatedBy(Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center), (double)((float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection), default(Vector2)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			Vector2 offset = Utils.RotatedBy(val, (double)(rot * Utils.NextFloat(Main.rand, 3.1f, 9.1f)), default(Vector2)) * new Vector2(Utils.NextFloat(Main.rand, 1.5f, 5.5f));
			Vector2 velOffset = Utils.RotatedBy(val, (double)(rot * Utils.NextFloat(Main.rand, 3.1f, 9.1f)), default(Vector2)) * new Vector2(Utils.NextFloat(Main.rand, 1.5f, 5.5f));
			GeneralParticleHandler.SpawnParticle((Particle)new MediumMistParticle(((Entity)target).Center + offset, velOffset * Utils.NextFloat(Main.rand, 1.5f, 3f), dustColor, dustColor2, Utils.NextFloat(Main.rand, 0.9f, 1.2f), 160f, Utils.NextFloat(Main.rand, 0.03f, -0.03f)), false, (GeneralDrawLayer?)null);
			Dust obj = Dust.NewDustPerfect(((Entity)target).Center + offset, 278, (Vector2?)new Vector2(velOffset.X, velOffset.Y), 0, Color.Lerp(dustColor, dustColor2, (float)Main.rand.Next(11) * 0.1f), 0.6f);
			obj.noGravity = true;
			obj.velocity = velOffset;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f);
		}
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("MiracleBlight").Type, 240, false);
		}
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 18), (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] - 42)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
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
			swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y - 0.3f;
			if (swingTime < 0f)
			{
				swingTime = 0f;
			}
			float rotation;
			for (rotation = ((ModProjectile)this).Projectile.rotation + Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f); rotation > (float)Math.PI; rotation -= (float)Math.PI * 2f)
			{
			}
			for (; rotation < -(float)Math.PI; rotation += (float)Math.PI * 2f)
			{
			}
			SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection > 0) ? 2 : 0);
			spriteEffects = (SpriteEffects)(spriteEffects | 1);
			lightColor = Main.hslToRgb(Math.Abs(rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue);
			((Color)(ref lightColor)).A = 0;
			texture = (Texture2D)ModContent.Request<Texture2D>("CalamityMod/Particles/TrientCircularSmear", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.8f, spriteEffects, 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("CalamityMod/Particles/SlashSmear", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime * 0.7f, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.2f, spriteEffects, 0f);
		}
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
