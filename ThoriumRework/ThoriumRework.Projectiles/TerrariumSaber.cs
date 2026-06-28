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

public class TerrariumSaber : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override string Texture => "ThoriumMod/Items/Terrarium/TerrariumSaber";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().TerrariumSaber;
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
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 68;
		((Entity)((ModProjectile)this).Projectile).height = 68;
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
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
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
						((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 34f * scaleMultiplier;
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
					((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 34f * scaleMultiplier;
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
				((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 34f * scaleMultiplier;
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
			((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 34f * scaleMultiplier;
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
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ModItem modItem = player.HeldItem.ModItem;
		if (modItem != null)
		{
			modItem.OnHitNPC(player, target, hit, damageDone);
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		Color glowColor = lightColor;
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
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/TerrariumSlash", (AssetRequestMode)2);
			glowColor = Color.Red;
			((Color)(ref glowColor)).A = 0;
			SpriteEffects spriteEffects = (SpriteEffects)(((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0) | 1);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 1.15f, spriteEffects, 0f);
			glowColor = Color.Orange;
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 0.95f, spriteEffects, 0f);
			glowColor = Color.Yellow;
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 0.8f, spriteEffects, 0f);
			glowColor = Color.Lime;
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 0.65f, spriteEffects, 0f);
			glowColor = Color.Blue;
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 0.55f, spriteEffects, 0f);
			glowColor = Color.Purple;
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2((float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : (-4)), (float)((((ModProjectile)this).Projectile.ai[0] < 2f) ? 2 : 4)) * player.Directions - Main.screenPosition, (Rectangle?)null, glowColor * swingTime * 0.85f, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 0.4f, spriteEffects, 0f);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
