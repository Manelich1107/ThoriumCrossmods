using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class MoonlightPro : ModProjectile
{
	public bool xStab;

	public bool yStab;

	public float rotateX;

	public float rotateXValue;

	public float rotateXShift;

	public float rotateY;

	public float rotateYValue;

	public float rotateYShift;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = 19;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).AIType = 49;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetThoriumPlayer().itemMoonlight || ((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			Vector2 flipOffset = default(Vector2);
			((Vector2)(ref flipOffset))._002Ector((float)((((Entity)player).direction == 1) ? 86 : 0), 0f);
			SpriteEffects effects = (SpriteEffects)(((Entity)player).direction == 1);
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.75f * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, flipOffset, 1f, effects, 0f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetThoriumPlayer().itemMoonlightTimer <= 0 && !player.GetThoriumPlayer().itemMoonlight)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)target).position, 20, 20, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1.25f).noGravity = true;
			}
			player.GetThoriumPlayer().itemMoonlight = true;
			player.GetThoriumPlayer().itemMoonlightTimer = 180;
		}
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector2 = player.RotatedRelativePoint(player.MountedCenter, false, true);
		Vector2 vector3 = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitY);
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			float num = (float)player.itemAnimation / (float)player.itemAnimationMax;
			float num2 = 1f - num;
			float num6 = 2f;
			for (int i = 0; (float)i < num6; i++)
			{
				Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 14, 14, 15, 0f, 0f, 255, default(Color), 1f);
				dust.velocity = Vector2.Normalize(vector2 - dust.position) * 2f;
				dust.position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(vector3, (double)(num2 * ((float)Math.PI * 2f) * 2f + (float)i / num6 * ((float)Math.PI * 2f)), default(Vector2)) * 10f;
				dust.scale = 1f + 0.6f * Utils.NextFloat(Main.rand);
				dust.velocity += vector3 * 3f;
				dust.noGravity = true;
			}
		}
		if (player.itemAnimation == 2)
		{
			((ModProjectile)this).Projectile.Kill();
			player.reuseDelay = 2;
		}
	}
}
