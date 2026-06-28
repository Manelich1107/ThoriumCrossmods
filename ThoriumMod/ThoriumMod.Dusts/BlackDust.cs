using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class BlackDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.scale *= 1.3f;
	}

	public override bool MidUpdate(Dust dust)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		float strength = dust.scale * 1.25f;
		if (strength > 1f)
		{
			strength = 1f;
		}
		Lighting.AddLight(dust.position, 0.15f * strength, 0.15f * strength, 0.15f * strength);
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		return new Color((float)(int)((Color)(ref lightColor)).R * 0.4f, (float)(int)((Color)(ref lightColor)).G * 0.4f, (float)(int)((Color)(ref lightColor)).B * 0.4f, 0f);
	}
}
