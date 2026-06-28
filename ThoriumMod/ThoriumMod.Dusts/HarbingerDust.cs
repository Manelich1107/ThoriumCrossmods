using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class HarbingerDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.scale *= 1.25f;
	}

	public override bool MidUpdate(Dust dust)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!dust.noGravity)
		{
			dust.velocity.Y += 0.05f;
		}
		if (!dust.noLight)
		{
			float strength = dust.scale * 1.4f;
			if (strength > 1f)
			{
				strength = 1f;
			}
			Lighting.AddLight(dust.position, 0.1f * strength, 0.4f * strength, 0.25f * strength);
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new Color((int)((Color)(ref lightColor)).R, (int)((Color)(ref lightColor)).G, (int)((Color)(ref lightColor)).B, 0);
	}
}
