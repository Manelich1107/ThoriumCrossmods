using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro1Shoot : MinionShotPro
{
	public override int ClonedType => 27;

	public override SoundStyle? SpawnSound => SoundID.Item21;

	public override void SafeSetDefaults()
	{
		tileBounceStyle = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width - 12;
		height = ((Entity)((ModProjectile)this).Projectile).height - 12;
		return ((ModProjectile)this).TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}
}
