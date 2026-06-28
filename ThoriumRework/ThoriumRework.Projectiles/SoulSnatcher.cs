using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles.Scythe;

namespace ThoriumRework.Projectiles;

public class SoulSnatcher : ScythePro
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).Projectile.light = 0f;
	}

	public override bool PreAI()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		float attackTime = (float)player.itemTime / (float)player.itemTimeMax * 3f;
		Vector2 posOff = Vector2.Zero;
		((ModProjectile)this).Projectile.timeLeft = player.itemTime - 1;
		if (attackTime > 2f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((ModProjectile)this).Projectile.ai[0];
			attackTime -= 2f;
			((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.6f, -1.35f, (float)Math.Sqrt(attackTime)) * (float)((Entity)player).direction * player.gravDir;
			((ModProjectile)this).Projectile.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.6f, -1.4f, (float)Math.Sqrt(attackTime)) * (float)((Entity)player).direction * player.gravDir - (float)Math.PI / 2f * (1f - player.gravDir) * (float)(-((Entity)player).direction);
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.rotation += (float)Math.PI;
			}
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.Opacity = MathHelper.Min(1f, (1f - attackTime) * 3f);
			}
			else
			{
				attackTime += 2f;
			}
		}
		else if (attackTime > 1f)
		{
			if ((((ModProjectile)this).Projectile.localAI[2] += 1f) == 1f)
			{
				SoundEngine.PlaySound(ref player.HeldItem.UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
			attackTime -= 1f;
			((Entity)player).direction = ((Entity)((ModProjectile)this).Projectile).direction;
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.5f, -0.6f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction * player.gravDir;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.5f, -0.6f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction * player.gravDir - (float)Math.PI / 2f * (1f - player.gravDir) * (float)(-((Entity)player).direction) + Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * (1f - attackTime), 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = (float)Math.PI / 2f * (float)((Entity)((ModProjectile)this).Projectile).direction;
			}
			player.compositeFrontArm.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)player).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * (1f - attackTime), 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				posOff += Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(0.1f * (float)Math.Sin((float)Math.PI * (1f - attackTime) * player.gravDir) * (float)(-((Entity)((ModProjectile)this).Projectile).direction)), default(Vector2)) * (1f - attackTime) * 360f;
			}
			else
			{
				attackTime += 1f;
			}
		}
		else
		{
			((Entity)player).direction = ((Entity)((ModProjectile)this).Projectile).direction;
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-1.35f, -0.5f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction * player.gravDir;
			((ModProjectile)this).Projectile.rotation = (float)Math.PI / 2f * (float)(-((Entity)((ModProjectile)this).Projectile).direction);
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.rotation += (float)Math.PI * (float)((Entity)((ModProjectile)this).Projectile).direction;
			}
			player.compositeFrontArm.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)player).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * attackTime, 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				posOff += ((Entity)((ModProjectile)this).Projectile).velocity * attackTime * 360f;
			}
		}
		if (attackTime <= 2f && ((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			posOff -= Utils.RotatedBy(Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * attackTime), default(Vector2)) * new Vector2(180f, (float)(54 * -((Entity)player).direction) * player.gravDir), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 180f;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.rotation += Utils.ToRotation(new Vector2(posOff.X * (float)((Entity)((ModProjectile)this).Projectile).direction, posOff.Y)) * (float)((Entity)((ModProjectile)this).Projectile).direction;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction * (int)player.gravDir;
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		projectile5.rotation += (float)Math.PI * (float)((ModProjectile)this).Projectile.spriteDirection;
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation + (1f - player.gravDir) * ((float)Math.PI / 2f)) + posOff;
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		for (int i = 0; i < 4; i++)
		{
			Vector2 pos = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).oldPosition, ((Entity)((ModProjectile)this).Projectile).position, (float)i * 0.25f) + ((Entity)((ModProjectile)this).Projectile).Size / 2f;
			pos = ((((ModProjectile)this).Projectile.ai[0] != 0f) ? (pos + (Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 8f * ((ModProjectile)this).Projectile.scale - new Vector2(7f))) : (pos + Utils.RotatedBy(new Vector2((float)Main.rand.Next((((ModProjectile)this).Projectile.spriteDirection < 0) ? (-29) : (-5), (((ModProjectile)this).Projectile.spriteDirection > 0) ? 30 : 6), -46f), (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * ((ModProjectile)this).Projectile.scale));
			Main.dust[Dust.NewDust(pos, (int)((ModProjectile)this).Projectile.ai[0] * 14, (int)((ModProjectile)this).Projectile.ai[0] * 10, ModContent.DustType<HarbingerDust>(), 0f, 0f, 0, default(Color), 0.75f)].noGravity = true;
			Main.dust[Dust.NewDust(pos, (int)((ModProjectile)this).Projectile.ai[0] * 14, (int)((ModProjectile)this).Projectile.ai[0] * 10, 87, 0f, 0f, 0, default(Color), 0.6f)].noGravity = true;
		}
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), Main.player[((ModProjectile)this).Projectile.owner].GetFrontHandPosition(Main.player[((ModProjectile)this).Projectile.owner].compositeFrontArm.stretch, Main.player[((ModProjectile)this).Projectile.owner].compositeFrontArm.rotation), ((Entity)((ModProjectile)this).Projectile).Center, 10f * ((ModProjectile)this).Projectile.scale, ref point);
		}
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 42f * ((ModProjectile)this).Projectile.scale, 16f * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 toUser = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation + (1f - player.gravDir) * ((float)Math.PI / 2f)) - ((Entity)((ModProjectile)this).Projectile).Center;
		float chainRotation = Utils.ToRotation(toUser);
		lightColor = Color.White;
		bool otherWay = ((ModProjectile)this).Projectile.ai[0] == 1f;
		chainRotation = ((!otherWay) ? (chainRotation - (float)Math.PI / 2f) : (chainRotation + (float)Math.PI / 2f));
		for (int i = 0; (float)i < ((Vector2)(ref toUser)).Length() / 16f; i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(toUser) * (float)i * 16f - Main.screenPosition, (Rectangle?)new Rectangle(4, 48, 10, 16), lightColor, chainRotation, new Vector2(5f, 8f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		if (otherWay)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(2, 66, 14, 24), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(7f, -8f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		else if (player.itemTime < player.itemTimeMax - 1)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 34, 46), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 25 : 9), 54f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f && ((ModProjectile)this).Projectile.localAI[0] == 1f && target.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
		{
			int healingOrbType1 = ModContent.ProjectileType<HealingOrbYellow>();
			int healingOrbType2 = ModContent.ProjectileType<HealingOrbTeal>();
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && player.ownedProjectileCounts[healingOrbType1] + player.ownedProjectileCounts[healingOrbType2] < 9)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center.X, ((Entity)target).Center.Y, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), Utils.NextBool(Main.rand) ? healingOrbType1 : healingOrbType2, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 5f), 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.localAI[0] = 2f;
		}
	}
}
