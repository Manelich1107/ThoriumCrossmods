using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ViolinceBow : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).DrawHeldProjInFrontOfHeldItemAndArms = true;
	}

	public override void AI()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		float attackTime = (((ModProjectile)this).Projectile.ai[0] -= 1f) / ((ModProjectile)this).Projectile.ai[1];
		if (((ModProjectile)this).Projectile.ai[0] < 1f)
		{
			player.compositeFrontArm.enabled = false;
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			if (((ModProjectile)this).Projectile.ai[0] < ((ModProjectile)this).Projectile.ai[1] * 0.5f)
			{
				((ModProjectile)this).Projectile.rotation = MathHelper.Lerp((float)Math.PI / 8f * (float)((Entity)player).direction * player.gravDir, 0f, ((ModProjectile)this).Projectile.ai[0] / ((ModProjectile)this).Projectile.ai[1] * 2f);
			}
			((ModProjectile)this).Projectile.timeLeft = 2;
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.rotation = (0f - ((float)Math.PI / 2f + ((ModProjectile)this).Projectile.rotation * (float)((Entity)player).direction * player.gravDir)) * (float)((Entity)player).direction;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((attackTime > 0.75f || attackTime < 0.25f) ? 2 : ((attackTime > 0.66f || attackTime < 0.33f) ? 3 : 0));
		}
		((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + new Vector2(MathHelper.SmoothStep(16f, 24f, Utils.RotatedBy(Vector2.UnitX, (double)(attackTime * (float)Math.PI), default(Vector2)).Y), -8f) * player.Directions;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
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
