using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class OrbLight : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		fadeOutTime = 33;
		fadeOutSpeed = 3;
		fadeInTime = 10;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * ((ModProjectile)this).Projectile.Opacity;
	}

	private float GetScalePulse(float value)
	{
		return Utils.Remap(value, -0.8f, 1f, 0.1f, 0.3f, true);
	}

	private float EaseOutQuad(float x)
	{
		return 1f - (1f - x) * (1f - x);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		float scalePulse = GetScalePulse(MathF.Sin(((ModProjectile)this).Projectile.ai[1] / 60f * ((float)Math.PI * 2f)));
		Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_NoOutline", (AssetRequestMode)2).Value;
		float scalePulseScale = 1.2f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		Color color2 = color * 0.35f;
		float scaleOffset = 0.1f + scalePulse * scalePulseScale;
		ProjectileExtras.DrawLikeVanilla(projectile, color2, texture, default(Vector2), null, default(Vector2), (float)Math.PI / 4f, scaleOffset);
		float rotSpeed = 0.02f * (float)Main.GameUpdateCount * (float)((Entity)((ModProjectile)this).Projectile).direction;
		scalePulseScale = 1.4f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		Color color3 = color * 0.35f;
		scaleOffset = 0.2f + scalePulse * scalePulseScale;
		float num = (float)Math.PI / 4f + rotSpeed;
		ProjectileExtras.DrawLikeVanilla(projectile2, color3, texture, default(Vector2), null, default(Vector2), num, scaleOffset);
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			rotSpeed = 0.015f * (float)Main.GameUpdateCount * (float)((Entity)((ModProjectile)this).Projectile).direction;
			float scaleAttack = Utils.Remap(18f - ((ModProjectile)this).Projectile.ai[0], 0f, 10f, 0f, 1f, true);
			scaleAttack = EaseOutQuad(scaleAttack) * 0.4f;
			float alphaAttack = ((ModProjectile)this).Projectile.ai[0] / 18f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			Color color4 = color * 0.4f * alphaAttack;
			num = 0.55f + scalePulse + scaleAttack;
			scaleOffset = (float)Math.PI / 4f + rotSpeed;
			ProjectileExtras.DrawLikeVanilla(projectile3, color4, texture, default(Vector2), null, default(Vector2), scaleOffset, num);
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		scaleOffset = scalePulse * 0.6f - 0.1f;
		num = 0f - ((ModProjectile)this).Projectile.rotation;
		ProjectileExtras.DrawLikeVanilla(projectile4, color, null, default(Vector2), null, default(Vector2), num, scaleOffset);
		return false;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.4f, 0.4f, 0.4f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.02f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 1f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 30f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		bool any = false;
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (!((Entity)target).active || target.dead || target == player || target.statLife >= target.statLifeMax2 || !(((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 160000f) || !Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
			{
				continue;
			}
			any = true;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Vector2 vector = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float speed = 5f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 2f, vector, ModContent.ProjectileType<OrbLight2>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
			}
		}
		if (any && Main.netMode != 1)
		{
			((ModProjectile)this).Projectile.ai[0] = 18f;
			for (int u = 0; u < 12; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 91, Utils.NextFloat(Main.rand, -3f, 3f) + ((Entity)((ModProjectile)this).Projectile).velocity.X * 1.5f, Utils.NextFloat(Main.rand, -3f, 3f) + ((Entity)((ModProjectile)this).Projectile).velocity.Y * 1.5f, 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		for (int u = 0; u < 5; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, 91, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		return false;
	}
}
