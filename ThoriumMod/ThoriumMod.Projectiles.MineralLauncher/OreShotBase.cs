using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.MineralLauncher;

public abstract class OreShotBase : ModProjectile
{
	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void AI()
	{
		Behavior();
	}

	public abstract void Behavior();
}
