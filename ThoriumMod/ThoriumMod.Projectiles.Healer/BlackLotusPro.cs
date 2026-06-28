using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class BlackLotusPro : BaseLotusPro<BlackLotusPro2>
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void GetVisualParams(out int dustType, out int goreType)
	{
		dustType = 54;
		goreType = ((ModType)this).Mod.Find<ModGore>("BlackLotusGore").Type;
	}
}
