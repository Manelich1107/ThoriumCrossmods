using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class ToxicDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity *= 0f;
		dust.noGravity = true;
		dust.noLight = true;
	}
}
