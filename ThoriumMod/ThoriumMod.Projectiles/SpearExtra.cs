using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SpearExtra : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		fadeOutTime = 10;
		fadeOutSpeed = 10;
		forwardRotation = true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, (int)((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f), (int)((float)((Entity)((ModProjectile)this).Projectile).height * 0.5f), 1, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.5f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.5f, 0, default(Color), 0.75f);
			obj.fadeIn = 1f + Utils.NextFloat(Main.rand) * 0.25f;
			obj.noGravity = true;
		}
		return true;
	}
}
