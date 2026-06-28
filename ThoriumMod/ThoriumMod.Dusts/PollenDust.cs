using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class PollenDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.scale *= 1.25f;
	}

	public override bool MidUpdate(Dust dust)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!dust.noLight)
		{
			float strength = dust.scale * 1.4f;
			if (strength > 1f)
			{
				strength = 1f;
			}
			Lighting.AddLight(dust.position, 0.2f * strength, 0.01f * strength, 0.075f * strength);
		}
		return false;
	}
}
