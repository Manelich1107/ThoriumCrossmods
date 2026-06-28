using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class DeathThroesThrow : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidThrowing>();
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void AI()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			((ModProjectile)this).Projectile.ai[1] *= -1f;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		float time = (float)((ModProjectile)this).Projectile.timeLeft / (0f - ((ModProjectile)this).Projectile.ai[1]);
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * (float)(Math.Sin(time * (float)Math.PI) + 0.5) * 2f;
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			player.compositeBackArm.enabled = true;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			player.compositeBackArm.rotation = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f;
			if (time > 0.9f || time < 0.1f)
			{
				player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
			}
			else if (time > 0.6f || time < 0.4f)
			{
				player.compositeBackArm.stretch = (CompositeArmStretchAmount)3;
			}
			else
			{
				player.compositeBackArm.stretch = (CompositeArmStretchAmount)0;
			}
			((Entity)((ModProjectile)this).Projectile).Center = player.GetBackHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation);
			((ModProjectile)this).Projectile.rotation = player.compositeBackArm.rotation + (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection;
		}
		else
		{
			((ModProjectile)this).DrawHeldProjInFrontOfHeldItemAndArms = true;
			((ModProjectile)this).Projectile.hide = true;
			if (time > 0.9f || time < 0.1f)
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
			}
			else if (time > 0.6f || time < 0.4f)
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
			}
			else
			{
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			}
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			((ModProjectile)this).Projectile.rotation = player.compositeFrontArm.rotation + (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Projectile.hide ? ((ModProjectile)this).Texture : ((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
