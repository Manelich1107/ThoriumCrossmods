using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RedemptionBardHealer.Projectiles;

public class KillswitchEngineer : ScythePro
{
	public override string Texture => "RedemptionBardHealer/Items/KillswitchEngineer";

	public override void SafeSetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 70;
		((Entity)((ModProjectile)this).Projectile).height = 106;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override bool PreAI()
	{
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		float swingTime = 0f;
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
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] - 0.75f) * 4f;
				swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(MathHelper.SmoothStep(135f, 80f, swingTime) * (float)((Entity)player).direction);
				armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.Lerp((float)Math.PI / 2f, (float)Math.PI / 4f, swingTime) * (float)((Entity)player).direction;
			}
			else
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				for (int e = 0; e < 4; e++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				}
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(135f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			if (((ModProjectile)this).Projectile.localAI[2] == 0f && ((ModProjectile)this).Projectile.ai[1] < ((ModProjectile)this).Projectile.ai[0] * 0.5f)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI && player.GetModPlayer<EnergyPlayer>().statEnergy >= 3)
				{
					int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), player.MountedCenter - player.Directions * 4f + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)((Entity)((ModProjectile)this).Projectile).height, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 16f, ModContent.ProjectileType<KillswitchWave>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, ((ModProjectile)this).Projectile.ai[2] * 1.25f, 0f, 0f);
					((Entity)Main.projectile[p]).Center = player.MountedCenter - player.Directions * 4f + Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * (float)((Entity)((ModProjectile)this).Projectile).height;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.localAI[2] += 1f;
			}
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] > 0.75f)
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] - 0.75f) * 4f;
				swing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.ToRadians(MathHelper.SmoothStep(135f, 80f, swingTime) * (float)((Entity)player).direction);
				armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.Lerp((float)Math.PI / 2f, (float)Math.PI / 4f, swingTime) * (float)((Entity)player).direction;
			}
			else
			{
				swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
				for (int i = 0; i < 4; i++)
				{
					swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
				}
				swing = MathHelper.Lerp(MathHelper.ToRadians(100f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			if (((ModProjectile)this).Projectile.localAI[2] == 0f && ((ModProjectile)this).Projectile.ai[1] < ((ModProjectile)this).Projectile.ai[0] * 0.5f)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI && player.GetModPlayer<EnergyPlayer>().statEnergy >= 3)
				{
					for (int j = -1; j <= 1; j++)
					{
						int p2 = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), player.MountedCenter - player.Directions * 4f + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)j * ((float)Math.PI / 4f)), default(Vector2)) * (float)((Entity)((ModProjectile)this).Projectile).height, Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)j * ((float)Math.PI / 4f) * 0.5f), default(Vector2)) * 16f, ModContent.ProjectileType<KillswitchBolt>(), ((ModProjectile)this).Projectile.damage / 3, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffSwing, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.localAI[2] += 1f;
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 51;
		}
		player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
		((ModProjectile)this).Projectile.rotation = swing;
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		return false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && player.GetModPlayer<EnergyPlayer>().statEnergy > player.GetModPlayer<EnergyPlayer>().energyMax / 3)
		{
			Vector2 shootDir = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Main.rand.Next(-100, 101) * 0.01f * ((float)Math.PI / 4f)), default(Vector2));
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center - shootDir * 96f, shootDir * 8f, ModContent.ProjectileType<KillswitchSlice>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		else
		{
			EnergyPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy += 3;
		}
		target.AddBuff(323, 600, false);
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
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		Vector2 lighting = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * (float)((Entity)((ModProjectile)this).Projectile).height * ((ModProjectile)this).Projectile.scale * 0.5f;
		lightColor = Lighting.GetColor((int)lighting.X / 16, (int)lighting.Y / 16) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 16), (float)(texture.Height - 20)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		lightColor = new Color(250, 250, 250, 0) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f), new Vector2((float)(texture.Width / 2 - ((ModProjectile)this).Projectile.spriteDirection * 16), (float)(texture.Height - 20)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		if (((ModProjectile)this).Projectile.ai[1] / ((ModProjectile)this).Projectile.ai[0] < 0.75f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			float swingTime = ((ModProjectile)this).Projectile.ai[1] / (((ModProjectile)this).Projectile.ai[0] * 0.75f);
			for (int e = 0; e < 4; e++)
			{
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
			}
			swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y - 0.4f;
			if (swingTime < 0f)
			{
				swingTime = 0f;
			}
			SpriteEffects spriteEffects = (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection > 0) ? 2 : 0);
			spriteEffects = (SpriteEffects)(spriteEffects | 1);
			texture = (Texture2D)ModContent.Request<Texture2D>("RedemptionBardHealer/Projectiles/Slash", (AssetRequestMode)2);
			lightColor = Color.Lerp(new Color(255, 146, 135, 0), new Color(223, 62, 55, 0), swingTime);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.4f, spriteEffects, 0f);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(4f, 2f) * player.Directions - Main.screenPosition, (Rectangle?)null, lightColor * swingTime, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale * 1.5f, spriteEffects, 0f);
		}
		lightColor = new Color(223, 62, 55, 0) * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		texture = (Texture2D)ModContent.Request<Texture2D>("Redemption/Textures/WhiteFlare", (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(48f * (float)((ModProjectile)this).Projectile.spriteDirection, -78f), (double)(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians((float)((ModProjectile)this).Projectile.spriteDirection * 15f) + (float)Math.PI / 2f), default(Vector2)) * ((ModProjectile)this).Projectile.scale - Main.screenPosition, (Rectangle?)null, lightColor, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.8f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[1] < ((ModProjectile)this).Projectile.ai[0] * 0.6f) || !(((ModProjectile)this).Projectile.ai[1] > ((ModProjectile)this).Projectile.ai[0] * 0.1f))
		{
			return false;
		}
		return null;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(((Entity)((ModProjectile)this).Projectile).direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		((Entity)((ModProjectile)this).Projectile).direction = reader.ReadInt32();
	}
}
