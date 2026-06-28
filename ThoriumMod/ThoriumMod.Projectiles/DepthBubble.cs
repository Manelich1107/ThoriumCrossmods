using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class DepthBubble : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.scale = 0.2f;
		((ModProjectile)this).Projectile.alpha = 80;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.light = 0.1f;
		((ModProjectile)this).DrawOffsetX = (int)(-10f + 10f * ((ModProjectile)this).Projectile.scale);
		((ModProjectile)this).AIType = 14;
		fadeOutTime = 30;
		fadeOutSpeed = 6;
	}

	public override void AI()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.scale < 1f)
		{
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.scale += 0.05f;
			}
			else
			{
				((ModProjectile)this).Projectile.scale = 1f;
			}
			if (((ModProjectile)this).Projectile.scale > 1f)
			{
				((ModProjectile)this).Projectile.scale = 1f;
			}
			((ModProjectile)this).DrawOffsetX = (int)(-10f + 10f * ((ModProjectile)this).Projectile.scale);
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
			((Entity)((ModProjectile)this).Projectile).Size = new Vector2(20f) * ((ModProjectile)this).Projectile.scale;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
			if (((ModProjectile)this).Projectile.scale < 1f)
			{
				return;
			}
		}
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = ((((Entity)((ModProjectile)this).Projectile).velocity.X != 0f) ? (((Entity)((ModProjectile)this).Projectile).velocity.X * 0.3f) : Utils.NextFloat(Main.rand, -1f, 1f));
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += ((ModProjectile)this).Projectile.localAI[0];
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && ((Entity)target).wet && !(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) > 1000000f) && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)target).Center, 1, 1))
			{
				if (target.GetThoriumPlayer().bubbleMagnet)
				{
					Vector2 direction = Utils.SafeNormalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center, -Vector2.UnitY) * 5f;
					((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 20f + direction) / 21f;
				}
				break;
			}
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.scale == 1f;
	}
}
