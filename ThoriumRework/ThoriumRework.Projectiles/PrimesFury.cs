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

public class PrimesFury : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override string Texture => "ThoriumMod/Items/Mechs/PrimesFury";

	public override string GlowTexture => "ThoriumMod/Glow/PrimesFury_Glow";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().PrimesFury;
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
				2,
				((ModProjectile)this).Projectile.type
			});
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
		((Entity)((ModProjectile)this).Projectile).width = 66;
		((Entity)((ModProjectile)this).Projectile).height = 66;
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
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		if (startPoint == 0f)
		{
			startPoint = ((ModProjectile)this).Projectile.ai[1];
		}
		float swingTime = 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.itemLocation = Vector2.Zero;
		scaleMultiplier = ((ModProjectile)this).Projectile.scale * player.GetAdjustedItemScale(player.HeldItem);
		if (((ModProjectile)this).Projectile.ai[1] <= 0f || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			if (((ModProjectile)this).Projectile.ai[0] < 4f)
			{
				player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
				player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
			}
			player.itemLocation = Vector2.Zero;
			swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
			Mod thorium = default(Mod);
			if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ((ModProjectile)this).Projectile.ai[0] == 2f && swingTime < 0.75f && ((ModProjectile)this).Projectile.localAI[0] == 0f)
			{
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), player.MountedCenter + Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * 12f, Vector2.Normalize(Main.MouseWorld - ((Entity)player).Center) * 16f, thorium.Find<ModProjectile>("PrimeSlice").Type, ((ModProjectile)this).Projectile.damage * 3, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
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
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			}
		}
		float num = ((ModProjectile)this).Projectile.ai[0];
		if (num != 0f && num != 5f)
		{
			if (num != 1f && num != 4f)
			{
				if (num == 2f)
				{
					float swing = MathHelper.Lerp(MathHelper.ToRadians(135f) * (float)((Entity)player).direction, MathHelper.ToRadians(135f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					float armSwing = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 36f * scaleMultiplier;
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
				}
			}
			else
			{
				float swing = MathHelper.Lerp(MathHelper.ToRadians(120f) * (float)((Entity)player).direction, MathHelper.ToRadians(120f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 36f * scaleMultiplier;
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
			}
		}
		else
		{
			float swing = MathHelper.Lerp(MathHelper.ToRadians(120f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(120f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 36f * scaleMultiplier;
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
		}
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, scaleMultiplier, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * ((((ModProjectile)this).Projectile.ai[0] < 2f) ? 0.5f : 1f), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, scaleMultiplier, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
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
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(2f, 4f) * player.Directions - Main.screenPosition, (Rectangle?)null, ((((ModProjectile)this).Projectile.ai[0] < 2f) ? (Color.Red * 0.5f) : (Color.Red * 0.75f)) * swingTime, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 2.1f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(2f, 4f) * player.Directions - Main.screenPosition, (Rectangle?)null, ((((ModProjectile)this).Projectile.ai[0] < 2f) ? (Color.Red * 0.5f) : (Color.Pink * 0.5f)) * swingTime, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 2.1f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
