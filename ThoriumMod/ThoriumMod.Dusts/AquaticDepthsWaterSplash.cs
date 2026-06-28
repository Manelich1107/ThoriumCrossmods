using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class AquaticDepthsWaterSplash : ModDust
{
	public override void SetStaticDefaults()
	{
		((ModDust)this).UpdateType = 33;
	}

	public override void OnSpawn(Dust dust)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		dust.alpha = 150;
		dust.velocity *= 0.5f;
		dust.velocity.Y += 1f;
	}
}
