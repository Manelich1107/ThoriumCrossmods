using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class Dandelizer : ModProjectile
{
	public override string GlowTexture => "SpookyBardHealer/Projectiles/GoldTrail";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = 2;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((Entity)player).direction * 0.3f;
		float swingRange = 30f * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		Vector2 shootDir = Utils.RotatedBy(Vector2.UnitX, (double)((float)player.itemAnimation * ((float)Math.PI * -2f) / (float)player.itemAnimationMax - (float)Math.PI), default(Vector2));
		((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + Utils.RotatedBy(shootDir * new Vector2(swingRange, ((ModProjectile)this).Projectile.ai[0]), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * swingRange;
		Vector2 toOwner = Vector2.Normalize(player.MountedCenter - ((Entity)((ModProjectile)this).Projectile).Center);
		int i = 0;
		while (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).Size * 0.25f, ((Entity)((ModProjectile)this).Projectile).width / 2, ((Entity)((ModProjectile)this).Projectile).height / 2) && (float)i < swingRange * 2f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).position = ((Entity)projectile2).position + toOwner;
			i++;
		}
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
		if (float.IsNaN(player.compositeFrontArm.rotation))
		{
			player.compositeFrontArm.rotation = 0f;
		}
		player.compositeFrontArm.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation)) - (float)Math.PI / 2f;
		if (player.itemAnimation < 2)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Spooky/Content/NPCs/Boss/Daffodil/DaffodilArm", (AssetRequestMode)2);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 toHand = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - ((Entity)((ModProjectile)this).Projectile).Center;
		float colorFlash = (float)Math.Sin((float)player.itemAnimation * (float)Math.PI / (float)player.itemAnimationMax);
		float chainRot = Utils.ToRotation(toHand) - (float)Math.PI / 2f;
		float chainLength = ((Vector2)(ref toHand)).Length() / (float)texture.Height;
		if (player.compositeFrontArm.enabled)
		{
			for (int i = 0; (float)i < chainLength * 2f; i++)
			{
				Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(toHand) * (float)i * (float)texture.Height / 2f - Main.screenPosition, (Rectangle?)null, Lighting.GetColor((int)((((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(toHand) * (float)i * (float)texture.Height / 2f).X / 16f), (int)((((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(toHand) * (float)i * (float)texture.Height / 2f).Y / 16f)) * ((ModProjectile)this).Projectile.Opacity, chainRot, new Vector2((float)(texture.Width / 2), 0f), ((ModProjectile)this).Projectile.scale * 0.5f, (SpriteEffects)((i % 2 != 0) ? 1 : 0), 0f);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		for (int j = 0; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset, (Rectangle?)null, Color.White, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.8f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.8f * colorFlash, (SpriteEffects)0, 0f);
		}
		for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[k]) && ((ModProjectile)this).Projectile.oldPos[k] != Vector2.Zero)
			{
				Texture2D obj = texture;
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[k] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color white = Color.White;
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[k] - ((ModProjectile)this).Projectile.oldPos[k - 1]);
				Vector2 val3 = new Vector2(2f, (float)texture.Height) * 0.5f;
				Vector2 val4 = ((ModProjectile)this).Projectile.oldPos[k - 1] - ((ModProjectile)this).Projectile.oldPos[k];
				Main.EntitySpriteDraw(obj, val, val2, white, num, val3, new Vector2(((Vector2)(ref val4)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.8f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.8f * colorFlash), (SpriteEffects)0, 0f);
			}
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.8f, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2);
		colorFlash = MathHelper.Max(0f, colorFlash * 2f - 1f);
		for (int l = 0; l < 2; l++)
		{
			Texture2D obj2 = texture;
			Vector2 val5 = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
			Color gold = Color.Gold;
			((Color)(ref gold)).A = 0;
			Main.EntitySpriteDraw(obj2, val5, (Rectangle?)null, gold * colorFlash * ((ModProjectile)this).Projectile.Opacity, (float)Math.PI / 2f * (float)l, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.8f, 1.2f) * colorFlash * 0.8f, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[2] == 1f || !target.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[2] = 1f;
		int healingOrbType = ModContent.ProjectileType<DandelizerHeal>();
		if (player.ownedProjectileCounts[healingOrbType] < 4)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center.X, ((Entity)target).Center.Y, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), healingOrbType, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			for (int u = 0; u < 10; u++)
			{
				Main.dust[Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 278, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 150, Color.Gold, 1f)].noGravity = true;
			}
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		bool trailHit = false;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			trailHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)((ModProjectile)this).Projectile.oldPos[i].X, (int)((ModProjectile)this).Projectile.oldPos[i].Y, projHitbox.Width, projHitbox.Height));
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox) || trailHit;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X)) ? 1 : (-1));
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
