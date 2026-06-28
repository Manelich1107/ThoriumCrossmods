using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class HealDust2 : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.rotation = 0f;
		dust.scale *= 1.15f;
		dust.velocity.X = 0f;
	}

	public override bool MidUpdate(Dust dust)
	{
		dust.rotation = 0f;
		dust.velocity.X = 0f;
		if (!dust.noGravity)
		{
			dust.velocity.Y += 0.075f;
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new Color((int)((Color)(ref lightColor)).R, (int)((Color)(ref lightColor)).G, (int)((Color)(ref lightColor)).B, 0);
	}
}
