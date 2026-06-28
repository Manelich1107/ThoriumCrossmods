using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class InfestedCastanet : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 3;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[1];
			((ModProjectile)this).Projectile.ai[1] *= -1f;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (((Entity)player).direction == -1)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)Math.PI;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			player.compositeBackArm.enabled = true;
			player.compositeBackArm.rotation = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection;
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)(1 - ((ModProjectile)this).Projectile.frame);
			((Entity)((ModProjectile)this).Projectile).Center = player.GetBackHandPosition(player.compositeBackArm.stretch, player.compositeBackArm.rotation) + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 10f;
			player.compositeBackArm.stretch = (CompositeArmStretchAmount)2;
		}
		else
		{
			((ModProjectile)this).DrawHeldProjInFrontOfHeldItemAndArms = true;
			((ModProjectile)this).Projectile.hide = true;
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.compositeFrontArm.enabled = true;
			player.compositeFrontArm.rotation = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f * (float)((ModProjectile)this).Projectile.spriteDirection;
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)(1 - ((ModProjectile)this).Projectile.frame);
			((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 10f;
		}
		if ((float)((ModProjectile)this).Projectile.timeLeft == (0f - ((ModProjectile)this).Projectile.ai[1]) / 2f)
		{
			for (int i = 0; i < 15; i++)
			{
				Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 30f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 41, ((Entity)((ModProjectile)this).Projectile).velocity.X * 4f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 4f, 100, default(Color), 1f)].noGravity = true;
			}
			for (int j = -1; j <= 1; j++)
			{
				ParticleOrchestrator.RequestParticleSpawn(false, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 20f + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 20f * (float)j), default(Vector2)) * 10f,
					MovementVector = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.PI / 20f * (float)j), default(Vector2)) * (6f - (float)Math.Abs(j) * 2f),
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Blue).X * 255f)
				}, (int?)null);
			}
		}
		((ModProjectile)this).Projectile.frame = (int)MathHelper.Lerp((float)Main.projFrames[((ModProjectile)this).Type], 0f, (float)((ModProjectile)this).Projectile.timeLeft / (0f - ((ModProjectile)this).Projectile.ai[1]));
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		Rectangle val = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - (float)projHitbox.Width * 0.5f), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - (float)projHitbox.Height * 0.5f), projHitbox.Width, projHitbox.Height);
		bool hit = ((Rectangle)(ref val)).Intersects(targetHitbox);
		Vector2 offset = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center + offset * 20f;
		if ((float)((ModProjectile)this).Projectile.timeLeft == (0f - ((ModProjectile)this).Projectile.ai[1]) / 2f)
		{
			for (int i = -1; i <= 1; i++)
			{
				hit |= Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), center, center + Utils.RotatedBy(offset, (double)((float)Math.PI / 20f * (float)i), default(Vector2)) * (64f - (float)Math.Abs(i) * 8f), 2f * ((ModProjectile)this).Projectile.scale, ref point);
			}
		}
		return hit;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
