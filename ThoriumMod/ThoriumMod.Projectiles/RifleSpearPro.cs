using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class RifleSpearPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 8;
		fadeInTime = 3;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bloodEssenceDonate < RifleSpear.BloodCount && target.IsHostile())
		{
			thoriumPlayer.bloodEssenceDonate++;
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 235, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
	}

	public override void AI()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		if (player.dead || player.frozen || player.itemAnimation == 2)
		{
			((ModProjectile)this).Projectile.Kill();
			if (player.itemAnimation == 2)
			{
				player.reuseDelay = 2;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.localAI[0] > 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] -= 1f;
		}
		float num = (float)player.itemAnimation / (float)player.itemAnimationMax;
		float num2 = 1f - num;
		float num3 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		float num4 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		float num5 = 22f;
		Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, false, true);
		Vector2 vector2 = vector;
		((Entity)((ModProjectile)this).Projectile).Center = vector;
		Vector2 spinningpoint = Utils.RotatedBy(new Vector2(1f, 0f), (double)((float)Math.PI + num2 * ((float)Math.PI * 2f)), default(Vector2)) * new Vector2(num4, ((ModProjectile)this).Projectile.ai[1]);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + (Utils.RotatedBy(spinningpoint, (double)num3, default(Vector2)) + Utils.RotatedBy(new Vector2(num4 + num5, 0f), (double)num3, default(Vector2)));
		Vector2 target = vector2 + Utils.RotatedBy(spinningpoint, (double)num3, default(Vector2)) + Utils.RotatedBy(new Vector2(num4 + num5 + 20f, 0f), (double)num3, default(Vector2));
		((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(target.Y - vector2.Y, target.X - vector2.X) + (float)Math.PI / 4f * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			((ModProjectile)this).DrawOriginOffsetX = (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 55f;
			((ModProjectile)this).DrawOffsetX = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += (float)Math.PI;
		}
		else
		{
			((ModProjectile)this).DrawOriginOffsetX = 0f - ((float)(((Entity)((ModProjectile)this).Projectile).width / 2) - 55f);
			((ModProjectile)this).DrawOffsetX = (int)(0f - ((ModProjectile)this).DrawOriginOffsetX) * 2;
		}
		Vector2 vector3 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitY);
		float num6 = 1f;
		for (int i = 0; (float)i < num6; i++)
		{
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Dust obj = Dust.NewDustDirect(center, 14, 14, 183, 0f, 0f, 110, default(Color), 1f);
			obj.velocity = Vector2.Normalize(obj.position - vector2) * 2f;
			obj.position = center + Utils.RotatedBy(vector3, (double)(num2 * ((float)Math.PI * 2f) * 2f + (float)i / num6 * ((float)Math.PI * 2f)), default(Vector2)) * 10f;
			obj.scale = 1f + 0.6f * Utils.NextFloat(Main.rand);
			obj.velocity += vector3 * 3f;
			obj.noGravity = true;
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
