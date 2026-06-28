using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ShinobiSlicerPro : ModProjectile
{
	public int collide = 3;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.08f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 154, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 50, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		if (collide != 0)
		{
			collide--;
			SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 154, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 50, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			return false;
		}
		return true;
	}
}
