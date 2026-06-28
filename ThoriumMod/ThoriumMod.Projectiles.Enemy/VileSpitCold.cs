using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Enemy;

public class VileSpitCold : VileSpit
{
	public override string Texture => "ThoriumMod/Projectiles/Enemy/VileSpit";

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModProjectile)this).Projectile.coldDamage = true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 4)
		{
			for (int k = 0; k < 5; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 92, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 150, default(Color), 1f).noGravity = true;
			}
		}
		return base.OnTileCollide(oldVelocity);
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		base.AI();
		if (((ModProjectile)this).Projectile.timeLeft > 3)
		{
			int num235 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 92, 0f, 0f, 175, default(Color), 0.5f);
			Dust obj = Main.dust[num235];
			obj.velocity *= 0f;
			obj.noGravity = true;
		}
	}
}
