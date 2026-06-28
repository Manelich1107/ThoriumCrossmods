using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro4Shoot : MinionShotPro
{
	public override int ClonedType => 95;

	public override SoundStyle? SpawnSound => SoundID.Item20;

	public override void SafeSetDefaults()
	{
		tileBounceStyle = 2;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Color(200, 200, 200, 25);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(39, 420, false);
	}
}
