using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class BatScythePro2 : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 58;
		((Entity)((ModProjectile)this).Projectile).height = 58;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 30;
		height = 30;
		return true;
	}

	public override void AI()
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) * 0.3f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 40f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			return;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		float num42 = 9f;
		float num43 = 4f;
		Vector2 vector2 = default(Vector2);
		((Vector2)(ref vector2))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.75f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.75f);
		float num44 = ((Entity)player).position.X + (float)(((Entity)player).width / 5) - vector2.X;
		float num45 = ((Entity)player).position.Y + (float)(((Entity)player).height / 5) - vector2.Y;
		float num46 = (float)Math.Sqrt(num44 * num44 + num45 * num45);
		if (num46 > 3000f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		if (num46 > 0f)
		{
			num46 = num42 / num46;
		}
		num44 *= num46;
		num45 *= num46;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < num44)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f && num44 > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num43;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.X > num44)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f && num44 < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num43;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num45)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f && num45 > 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num43;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num45)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f && num45 < 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num43;
			}
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Rectangle rectangle = ((ModProjectile)this).Projectile.getRect();
			Rectangle value2 = player.getRect();
			if (((Rectangle)(ref rectangle)).Intersects(value2))
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[0] = 1f;
		return false;
	}
}
