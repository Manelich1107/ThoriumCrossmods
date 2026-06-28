using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class Pumpkaracas : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 0;
		((Entity)((ModProjectile)this).Projectile).height = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!((Entity)player).active || player.dead || player.itemAnimation == 0 || !(player.HeldItem.ModItem is global::SpookyBardHealer.Items.Pumpkaracas))
		{
			player.compositeFrontArm.enabled = false;
			player.compositeBackArm.enabled = false;
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		float swingAround = (float)Math.Sin((float)player.itemAnimation * (float)Math.PI / (float)player.itemAnimationMax);
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			player.compositeFrontArm.rotation = (-(float)Math.PI / 4f - swingAround * ((float)Math.PI / 2f)) * (float)((Entity)player).direction;
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
			((ModProjectile)this).Projectile.rotation = swingAround * ((float)Math.PI / 4f) * 0.2f * (float)(-((Entity)player).direction);
		}
		else
		{
			player.compositeBackArm.enabled = true;
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
			player.compositeBackArm.rotation = ((float)Math.PI * -3f / 4f + swingAround * ((float)Math.PI / 2f)) * (float)((Entity)player).direction;
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation) + Utils.RotatedBy(Vector2.UnitY, (double)player.compositeBackArm.rotation, default(Vector2)) * 12f;
			((ModProjectile)this).Projectile.rotation = swingAround * ((float)Math.PI / 4f) * 0.4f * (float)((Entity)player).direction;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		int upsideDown = (int)Main.player[((ModProjectile)this).Projectile.owner].gravDir;
		if (upsideDown == -1)
		{
			spriteEffects = (SpriteEffects)(spriteEffects | 2);
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 18, 42), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(9 - ((ModProjectile)this).Projectile.spriteDirection * 5), (float)(21 + upsideDown * 15)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		}
		else
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, 44, 38, 38), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(19 - ((ModProjectile)this).Projectile.spriteDirection * 15), (float)((upsideDown == 1) ? 32 : 6)), ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
