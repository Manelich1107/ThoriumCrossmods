using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class IllumiteBlade : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override string Texture => "ThoriumMod/Items/Illumite/IllumiteBlade";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().IllumiteBlade;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 52;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		if (startPoint == 0f)
		{
			startPoint = ((ModProjectile)this).Projectile.ai[1];
		}
		float swingTime = 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		scaleMultiplier = ((ModProjectile)this).Projectile.scale * player.GetAdjustedItemScale(player.HeldItem);
		if (((ModProjectile)this).Projectile.ai[1] <= 0f || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			if (((ModProjectile)this).Projectile.ai[0] < 2f)
			{
				player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
				player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
				player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
				player.compositeFrontArm.enabled = true;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
				{
					player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
				}
				((ModProjectile)this).Projectile.hide = true;
			}
			else
			{
				player.compositeBackArm.enabled = true;
			}
			player.itemLocation = Vector2.Zero;
			swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
			for (int e = 0; e < 3; e++)
			{
				swingTime = MathHelper.SmoothStep(0f, 1f, swingTime);
			}
			if (((ModProjectile)this).Projectile.ai[1] > startPoint)
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
				swingTime = 1f;
			}
			else if (((ModProjectile)this).Projectile.ai[1] <= startPoint * 0.6f && ((ModProjectile)this).Projectile.ai[0] < 2f && ((ModProjectile)this).Projectile.localAI[0] == 0f)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), player.MountedCenter, Vector2.Normalize(Main.MouseWorld - player.MountedCenter), ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, ((ModProjectile)this).Projectile.ai[0] + 2f, startPoint, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			Mod thorium = default(Mod);
			if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ((((ModProjectile)this).Projectile.ai[1] <= startPoint * 0.45f && ((ModProjectile)this).Projectile.localAI[1] == 1f) || (((ModProjectile)this).Projectile.ai[1] <= startPoint * 0.55f && ((ModProjectile)this).Projectile.localAI[1] == 0f)))
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					int who = 0;
					float maxRange = 800f;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
						{
							maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
							who = i + 1;
						}
					}
					if (who > 0)
					{
						Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 52f;
						int z2 = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - spawnPos) * 12f, thorium.Find<ModProjectile>("IllumiteBeam").Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				((ModProjectile)this).Projectile.localAI[1] += 1f;
			}
		}
		float num = ((ModProjectile)this).Projectile.ai[0];
		if (num != 0f)
		{
			if (num != 1f)
			{
				if (num != 2f)
				{
					if (num == 3f)
					{
						float swing = MathHelper.Lerp(MathHelper.ToRadians(110f) * (float)((Entity)player).direction, MathHelper.ToRadians(110f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
						((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 26f * scaleMultiplier;
						((ModProjectile)this).Projectile.rotation = swing;
						player.compositeBackArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
						if (scaleMultiplier > 1.125f)
						{
							player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
						}
						else if (scaleMultiplier > 1.0625f)
						{
							player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
						}
						else
						{
							player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
						}
						((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
						((Entity)((ModProjectile)this).Projectile).Center = player.GetBackHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
					}
				}
				else
				{
					float swing = MathHelper.Lerp(MathHelper.ToRadians(110f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(110f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 26f * scaleMultiplier;
					((ModProjectile)this).Projectile.rotation = swing;
					player.compositeBackArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
					if (scaleMultiplier > 1.125f)
					{
						player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
					}
					else if (scaleMultiplier > 1.0625f)
					{
						player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
					}
					else
					{
						player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
					}
					((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
					((Entity)((ModProjectile)this).Projectile).Center = player.GetBackHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
				}
			}
			else
			{
				float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(135f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 26f * scaleMultiplier;
				((ModProjectile)this).Projectile.rotation = swing;
				player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
				if (scaleMultiplier > 1.125f)
				{
					player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
				}
				else if (scaleMultiplier > 1.0625f)
				{
					player.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
				}
				else
				{
					player.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
				}
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
				((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
			}
		}
		else
		{
			float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 26f * scaleMultiplier;
			((ModProjectile)this).Projectile.rotation = swing;
			player.compositeFrontArm.rotation = armSwing - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
			if (scaleMultiplier > 1.125f)
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			}
			else if (scaleMultiplier > 1.0625f)
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
			}
			else
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
			}
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
		}
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			target.AddBuff(thorium.Find<ModBuff>("IlluminatedNPC").Type, 600, false);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(startPoint);
		writer.Write(scaleMultiplier);
		writer.Write(((Entity)((ModProjectile)this).Projectile).direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		startPoint = reader.ReadSingle();
		scaleMultiplier = reader.ReadSingle();
		((Entity)((ModProjectile)this).Projectile).direction = reader.ReadInt32();
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity).X * 4f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2) * scaleMultiplier), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity).Y * 4f - (float)(((Entity)((ModProjectile)this).Projectile).height / 2) * scaleMultiplier), (int)((float)((Entity)((ModProjectile)this).Projectile).width * scaleMultiplier), (int)((float)((Entity)((ModProjectile)this).Projectile).height * scaleMultiplier));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, scaleMultiplier, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
		swingTime = ((!(swingTime >= 0.5f)) ? (swingTime * 2f) : MathHelper.Lerp(1f, 0f, swingTime));
		for (int i = 0; i < 2; i++)
		{
			swingTime *= swingTime;
		}
		swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y - 0.1f;
		if (!(swingTime < 0f))
		{
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, new Color(250, 136, 189, 0) * swingTime * 0.75f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 1.825f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, new Color(229, 37, 114, 0) * swingTime * 0.25f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 1.825f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
