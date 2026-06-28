using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace CalamityBardHealer.Projectiles;

public class IrradiatedKusarigama : ScythePro
{
	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override bool PreAI()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		float attackTime = (float)player.itemTime / (float)player.itemTimeMax * 3f;
		Vector2 posOff = Vector2.Zero;
		((ModProjectile)this).Projectile.timeLeft = player.itemTime - 1;
		bool emit = false;
		if (attackTime > 2f)
		{
			attackTime -= 2f;
			((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.6f, -1.35f, attackTime) * (float)((Entity)player).direction;
			((ModProjectile)this).Projectile.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.7f, -1.5f, attackTime) * (float)((Entity)player).direction;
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
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.5f, -0.6f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = (float)Math.PI * MathHelper.SmoothStep(-0.6f, -0.7f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * (1f - attackTime), 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			player.compositeFrontArm.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)player).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * (1f - attackTime), 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				posOff += Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(0.1f * (float)Math.Sin((float)Math.PI * (1f - attackTime)) * (float)(-((Entity)((ModProjectile)this).Projectile).direction)), default(Vector2)) * (1f - attackTime) * 540f;
			}
			else
			{
				attackTime += 1f;
			}
		}
		else
		{
			((Entity)player).direction = ((Entity)((ModProjectile)this).Projectile).direction;
			player.compositeFrontArm.rotation = (float)Math.PI * MathHelper.SmoothStep(-1.35f, -0.5f, attackTime) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			((ModProjectile)this).Projectile.rotation = -1.8849558f * (float)((Entity)((ModProjectile)this).Projectile).direction + Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			player.compositeFrontArm.rotation += Utils.ToRotation(new Vector2(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)player).direction, ((Entity)((ModProjectile)this).Projectile).velocity.Y)) * MathHelper.Clamp(3f * attackTime, 0f, 1f) * (float)((Entity)((ModProjectile)this).Projectile).direction;
			if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				posOff += ((Entity)((ModProjectile)this).Projectile).velocity * attackTime * 540f;
			}
			emit = true;
		}
		if (attackTime <= 2f && ((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			posOff -= Utils.RotatedBy(Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * attackTime), default(Vector2)) * new Vector2(270f, (float)(54 * -((Entity)player).direction)), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 270f;
			emit = true;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)Math.PI * (float)((ModProjectile)this).Projectile.spriteDirection;
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + posOff;
		if (emit)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 0f && Main.myPlayer == ((Entity)player).whoAmI)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2CircularEdge(Main.rand, 4f, 4f), ModContent.ProjectileType<IrradiatedVortex>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 75, 0f, 0f, 0, default(Color), ((ModProjectile)this).Projectile.scale * 1.6f)].noGravity = true;
			}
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
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 toUser = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - ((Entity)((ModProjectile)this).Projectile).Center;
		float chainRotation = Utils.ToRotation(toUser);
		bool otherWay = ((ModProjectile)this).Projectile.ai[0] == 1f;
		chainRotation = ((!otherWay) ? (chainRotation - (float)Math.PI / 2f) : (chainRotation + (float)Math.PI / 2f));
		for (int i = 0; (float)i < ((Vector2)(ref toUser)).Length() / 6f; i++)
		{
			Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(toUser) * (float)i * 6f;
			if (i % 2 == 0)
			{
				Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, (Rectangle?)new Rectangle(16, 44, 8, 8), Lighting.GetColor((int)(drawPos.X / 16f), (int)(drawPos.Y / 16f)), chainRotation, new Vector2(4f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
			else
			{
				Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 44, 12, 8), Lighting.GetColor((int)(drawPos.X / 16f), (int)(drawPos.Y / 16f)), chainRotation, new Vector2(6f, 4f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		if (otherWay)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 54, 18, 18), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2(9f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		else if (player.itemTime < player.itemTimeMax - 1)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 34, 42), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? (texture.Width - 4) : 4), 42f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2CircularEdge(Main.rand, 4f, 4f), ModContent.ProjectileType<IrradiatedVortex>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
		}
		target.AddBuff(70, 300, false);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("SulphuricPoisoning").Type, 240, false);
		}
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 1f && Main.player[((ModProjectile)this).Projectile.owner].ownedProjectileCounts[ModContent.ProjectileType<IrradiatedOasis>()] < 3)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2Circular(Main.rand, 12f, 12f), ModContent.ProjectileType<IrradiatedOasis>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
