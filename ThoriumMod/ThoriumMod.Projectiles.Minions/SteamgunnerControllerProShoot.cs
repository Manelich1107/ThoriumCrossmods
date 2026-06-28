using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class SteamgunnerControllerProShoot : MinionShotPro
{
	public override int ClonedType => 242;

	public override SoundStyle? SpawnSound
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			SoundStyle item = SoundID.Item40;
			((SoundStyle)(ref item)).Volume = 0.8f;
			return item;
		}
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.SummonTagDamageMultiplier[((ModProjectile)this).Projectile.type] = 1f;
	}

	public override void SafeSetDefaults()
	{
		base.SafeSetDefaults();
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}
}
