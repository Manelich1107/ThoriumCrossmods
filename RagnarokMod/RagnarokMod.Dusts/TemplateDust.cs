using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Dusts;

public class TemplateDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.noGravity = true;
		dust.noLight = false;
	}
}
