using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class SpikeBombPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.alpha = 30;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 900;
		((ModProjectile)this).AIType = 24;
		fadeOutTime = 30;
		fadeOutSpeed = 7;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<SpikeBombBoom>(), (int)((double)((ModProjectile)this).Projectile.damage * 0.5), 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
