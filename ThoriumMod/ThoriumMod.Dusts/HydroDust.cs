using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class HydroDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.velocity.Y = (float)Main.rand.Next(-10, 6) * 0.1f;
		dust.velocity.X *= 0.3f;
		dust.scale *= 0.7f;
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
			Lighting.AddLight(dust.position, 0.1f * strength, 0.2f * strength, 0.7f * strength);
		}
		return false;
	}

	public override bool Update(Dust dust)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (WorldGen.SolidTile(Framing.GetTileSafely((int)dust.position.X / 16, (int)dust.position.Y / 16)))
		{
			dust.noLight = true;
		}
		return true;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return new Color((int)((Color)(ref lightColor)).R, (int)((Color)(ref lightColor)).G, (int)((Color)(ref lightColor)).B, 25);
	}
}
