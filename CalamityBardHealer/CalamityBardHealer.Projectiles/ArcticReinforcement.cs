using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ArcticReinforcement : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float attackTime = (((ModProjectile)this).Projectile.ai[0] -= 1f) / ((ModProjectile)this).Projectile.ai[1];
		if (((ModProjectile)this).Projectile.ai[0] < 1f)
		{
			player.compositeFrontArm.enabled = false;
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep((float)Math.PI / 4f, -(float)Math.PI / 2f, attackTime) * (float)((Entity)player).direction * player.gravDir;
		if (player.gravDir < 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)((Entity)player).direction * ((float)Math.PI / 2f);
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.rotation = (0f - MathHelper.SmoothStep(0f, (float)Math.PI * 3f / 4f, attackTime)) * (float)((Entity)player).direction * player.gravDir;
		if (((ModProjectile)this).Projectile.ai[2] > 480f)
		{
			player.compositeFrontArm.rotation -= (float)Math.PI / 2f * (float)((Entity)player).direction * player.gravDir;
		}
		else if (player.gravDir < 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= (float)((Entity)player).direction * (float)Math.PI;
		}
		player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((attackTime > 0.75f || attackTime < 0.25f) ? 2 : ((attackTime > 0.66f || attackTime < 0.33f) ? 3 : 0));
		((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter - player.Directions * 4f + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation + ((((ModProjectile)this).Projectile.ai[2] > 480f) ? (-(float)Math.PI / 4f) : ((float)Math.PI / 4f)) * (float)((Entity)player).direction) * (MathHelper.SmoothStep(12f, 16f, Utils.RotatedBy(Vector2.UnitX, (double)(attackTime * (float)Math.PI), default(Vector2)).Y) + ((((ModProjectile)this).Projectile.ai[2] > 480f) ? 6f : 2f)) * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		((Entity)((ModProjectile)this).Projectile).position.Y += player.gfxOffY;
		((ModProjectile)this).Projectile.localAI[0] = player.itemLocation.X;
		((ModProjectile)this).Projectile.localAI[1] = player.itemLocation.Y;
		player.itemLocation = Vector2.Zero;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture.Replace("Projectile", "Item"), (AssetRequestMode)2).Value;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 v = default(Vector2);
		((Vector2)(ref v))._002Ector(((ModProjectile)this).Projectile.localAI[0], ((ModProjectile)this).Projectile.localAI[1]);
		v.Y += player.gfxOffY;
		SpriteEffects spriteEffects = (SpriteEffects)(((Entity)player).direction < 0);
		if (player.gravDir < 0f)
		{
			spriteEffects = (SpriteEffects)(spriteEffects | 2);
			v.Y += texture.Height;
		}
		Main.EntitySpriteDraw(texture, v - Main.screenPosition, (Rectangle?)null, lightColor, player.itemRotation, new Vector2((float)texture.Width * 0.5f - (float)texture.Width * 0.5f * (float)((Entity)player).direction, (float)texture.Height), player.GetAdjustedItemScale(player.HeldItem), spriteEffects, 0f);
		return true;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
