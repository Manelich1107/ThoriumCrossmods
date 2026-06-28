using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Projectiles;

public class DemonBloodSword : ModProjectile
{
	private float scaleMultiplier;

	private float startPoint;

	public override string Texture => "ThoriumMod/Items/DemonBlood/DemonBloodSword";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().DemonBloodSword;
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
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 58;
		((Entity)((ModProjectile)this).Projectile).height = 58;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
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
			player.itemTime = (int)((ModProjectile)this).Projectile.ai[1];
			player.itemAnimation = (int)((ModProjectile)this).Projectile.ai[1];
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
			if (((ModProjectile)this).Projectile.ai[1] < startPoint * 0.75f && player.GetModPlayer<ThoriumPlayer>().bloodHarvest && ((ModProjectile)this).Projectile.localAI[0] == 0f)
			{
				Mod thorium = default(Mod);
				if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && Main.myPlayer == ((Entity)player).whoAmI)
				{
					int z = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), player.MountedCenter + ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).velocity, thorium.Find<ModProjectile>("DemonBloodSwordPro").Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				player.ChangeDir((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
			}
		}
		float num = ((ModProjectile)this).Projectile.ai[0];
		if (num != 0f)
		{
			if (num == 1f)
			{
				float swing = MathHelper.Lerp(MathHelper.ToRadians(120f) * (float)(-((Entity)player).direction), MathHelper.ToRadians(120f) * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)(-((Entity)player).direction), (float)Math.PI / 2f * (float)((Entity)player).direction, swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
				((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 30f * scaleMultiplier;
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
		}
		else
		{
			float swing = MathHelper.Lerp(MathHelper.ToRadians(120f) * (float)((Entity)player).direction, MathHelper.ToRadians(120f) * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			float armSwing = MathHelper.Lerp((float)Math.PI / 2f * (float)((Entity)player).direction, (float)Math.PI / 2f * (float)(-((Entity)player).direction), swingTime) + Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			((Entity)((ModProjectile)this).Projectile).Center = Utils.ToRotationVector2(swing) * 30f * scaleMultiplier;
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
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().DemonBloodEffect_ModifyHit(target, ref modifiers);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.GetModPlayer<ThoriumPlayer>().DemonBloodEffect_OnHit(((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null), target, hit, damageDone);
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
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, scaleMultiplier, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float swingTime = ((ModProjectile)this).Projectile.ai[1] / startPoint;
		swingTime = ((!(swingTime >= 0.5f)) ? (swingTime * 2f) : MathHelper.Lerp(1f, 0f, swingTime));
		for (int i = 0; i < 2; i++)
		{
			swingTime *= swingTime;
		}
		swingTime = Utils.RotatedBy(Vector2.UnitX, (double)(swingTime * (float)Math.PI), default(Vector2)).Y - 0.1f;
		if (!(swingTime < 0f) && !(((ModProjectile)this).Projectile.ai[0] > 1f))
		{
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(2f, 4f) * player.Directions - Main.screenPosition, (Rectangle?)null, new Color(255, 174, 66, 0) * 0.7f * swingTime, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 1.6f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
			texture = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture, player.MountedCenter - new Vector2(2f, 4f) * player.Directions - Main.screenPosition, (Rectangle?)null, new Color(255, 32, 62, 0) * 0.9f * swingTime, ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 8f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scaleMultiplier * 1.85f, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection != 1) ? 2 : 0), 0f);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
