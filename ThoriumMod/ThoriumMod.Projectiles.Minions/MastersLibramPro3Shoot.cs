using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro3Shoot : MinionShotPro
{
	public override int ClonedType => 45;

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void SafeSetDefaults()
	{
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}
}
