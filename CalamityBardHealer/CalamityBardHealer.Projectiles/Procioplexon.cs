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

public class Procioplexon : ScythePro
{
	private bool shouldSpin;

	public override string Texture => "CalamityBardHealer/Items/Procioplexon";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityEntropy");
	}

	public override void SafeSetStaticDefaults()
	{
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
		((Entity)((ModProjectile)this).Projectile).width = 90;
		((Entity)((ModProjectile)this).Projectile).height = 140;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 4;
		((ModProjectile)this).Projectile.ArmorPenetration = 100;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.ArmorPenetration = 75;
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
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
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
					if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.Procioplexon p)
					{
						shouldSpin = p.spin >= 3;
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
					if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.Procioplexon p2)
					{
						shouldSpin = p2.spin >= 3;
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
					int p3 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), Main.MouseWorld - shootDir * 480f, shootDir * 16f, ModContent.ProjectileType<ProcioplexonSlash>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p3, 0f, 0f, 0f, 0, 0, 0);
					p3 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)((Entity)((ModProjectile)this).Projectile).height * 0.6f, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f, ModContent.ProjectileType<ProcioplexonWave>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p3, 0f, 0f, 0f, 0, 0, 0);
				}
				else
				{
					for (int j = 0; j < 3; j++)
					{
						int p4 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<ProcioplexonVortex>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, (float)j * 15f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p4, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.localAI[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 17;
		}
		player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		((ModProjectile)this).Projectile.rotation = swing;
		if (swingDelta > 0f)
		{
			for (int k = 0; k < (int)MathHelper.ToDegrees(swingDelta); k++)
			{
				Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 20f, 20f) * ((ModProjectile)this).Projectile.scale + Utils.RotatedBy(new Vector2(84f, 40f * (float)(-((Entity)((ModProjectile)this).Projectile).direction)), (double)(((ModProjectile)this).Projectile.rotation - (MathHelper.ToRadians((float)(k + 1)) * 2f + ((float)((Entity)player).direction - 1f) * 0.5f * ((float)Math.PI / 4f)) * (float)((Entity)((ModProjectile)this).Projectile).direction), default(Vector2)) * ((ModProjectile)this).Projectile.scale;
				Vector2? val2 = Vector2.Zero;
				Color slateBlue = Color.SlateBlue;
				((Color)(ref slateBlue)).A = 0;
				Dust obj = Dust.NewDustPerfect(val, 135, val2, 200, slateBlue, ((ModProjectile)this).Projectile.scale);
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		Color dustColor = Color.SlateBlue;
		for (int i = 0; i < 10; i++)
		{
			float rot = MathHelper.ToRadians(MathHelper.ToRadians(36f) * (float)i);
			Vector2 val = Utils.RotatedBy(Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center), (double)((float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection), default(Vector2)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			Vector2 offset = Utils.RotatedBy(val, (double)(rot * Utils.NextFloat(Main.rand, 3.1f, 9.1f)), default(Vector2)) * new Vector2(Utils.NextFloat(Main.rand, 1.5f, 5.5f));
			Vector2 velOffset = Utils.RotatedBy(val, (double)(rot * Utils.NextFloat(Main.rand, 3.1f, 9.1f)), default(Vector2)) * new Vector2(Utils.NextFloat(Main.rand, 1.5f, 5.5f));
			GeneralParticleHandler.SpawnParticle((Particle)new MediumMistParticle(((Entity)target).Center + offset, velOffset * Utils.NextFloat(Main.rand, 1.5f, 3f), dustColor, dustColor, Utils.NextFloat(Main.rand, 0.9f, 1.2f), 160f, Utils.NextFloat(Main.rand, 0.03f, -0.03f)), false, (GeneralDrawLayer?)null);
			Dust obj = Dust.NewDustPerfect(((Entity)target).Center + offset, 135, (Vector2?)new Vector2(velOffset.X, velOffset.Y), 0, dustColor, 0.6f);
			obj.noGravity = true;
			obj.velocity = velOffset;
			obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f);
		}
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			target.AddBuff(entropy.Find<ModBuff>("LifeOppress").Type, 600, false);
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 18), (float)(texture.Height - 42)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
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
			lightColor = Color.SlateBlue;
			((Color)(ref lightColor)).A = 0;
			texture = (Texture2D)ModContent.Request<Texture2D>("CalamityMod/Particles/TrientCircularSmear", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.6f, spriteEffects, 0f);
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
