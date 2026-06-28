using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class UselessStaffPro6 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public int GravityTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).SetDefaults();
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 420;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override void AI()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 410)
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y /= 1.0065f;
		GravityTimer++;
		if (GravityTimer >= 0)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 1.05f;
			GravityTimer = -15;
		}
		for (int num363 = 0; num363 < 3; num363++)
		{
			float velX = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
			float velY = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
			int index = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 33, 0f, 0f, 75, default(Color), 2f);
			Dust obj = Main.dust[index];
			obj.position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - velX;
			obj.position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - velY;
			obj.velocity *= 0f;
			obj.noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
