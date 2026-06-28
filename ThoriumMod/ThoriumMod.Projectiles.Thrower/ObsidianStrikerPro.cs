using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ObsidianStrikerPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 10;
		((ModProjectile)this).Projectile.timeLeft = 180;
		xRotationSpeed = 0.05f;
		fadeOutTime = 20;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		if (((ModProjectile)this).Projectile.penetrate == 1)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
		}
	}

	public override void AI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 8f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.5f;
		}
		if (((Entity)((ModProjectile)this).Projectile).position == ((Entity)((ModProjectile)this).Projectile).oldPosition)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 12; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 50, default(Color), 1.35f);
			Main.dust[dust].noGravity = true;
		}
	}
}
