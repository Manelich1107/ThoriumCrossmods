using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

/// <summary>
/// Basic class for copying vanilla projectiles safely without having to set .minion = true on vanilla projectiles (as this one sets MinionShot).
/// <br>Some complex projectiles might need adjustments, as this only clones Texture, SetDefaults (by extension AI), and Kill behavior.</br>
/// </summary>
public abstract class MinionShotPro : ThoriumProjectile
{
	private bool spawned;

	public abstract int ClonedType { get; }

	public virtual SoundStyle? SpawnSound => SoundID.Item8;

	public override string Texture => "Terraria/Images/Projectile_" + ClonedType;

	public override LocalizedText DisplayName => Lang.GetProjectileName(ClonedType);

	public sealed override void SetStaticDefaults()
	{
		Sets.MinionShot[((ModProjectile)this).Projectile.type] = true;
		Main.projFrames[((ModProjectile)this).Projectile.type] = Main.projFrames[ClonedType];
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(ClonedType);
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).AIType = ClonedType;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void AI()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!spawned)
		{
			spawned = true;
			if (SpawnSound.HasValue)
			{
				SoundStyle value = SpawnSound.Value;
				SoundEngine.PlaySound(ref value, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
		}
		SafeAI();
	}

	public virtual void SafeAI()
	{
	}

	public override bool PreKill(int timeLeft)
	{
		((ModProjectile)this).Projectile.type = ClonedType;
		return ((ModProjectile)this).PreKill(timeLeft);
	}
}
