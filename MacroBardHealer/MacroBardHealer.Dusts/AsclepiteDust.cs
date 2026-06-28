using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace MacroBardHealer.Dusts;

public class AsclepiteDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.noLight = true;
		dust.scale = Utils.NextFloat(Main.rand, 1f, 1.35f);
	}

	public override bool Update(Dust dust)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity.Y = dust.velocity.Y + 0.025f;
		dust.position += dust.velocity;
		dust.scale -= 0.02f;
		dust.rotation += (dust.velocity.Y - dust.velocity.X) / 5f;
		if (dust.scale < 0f)
		{
			dust.active = false;
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color((int)((Color)(ref lightColor)).R, (int)((Color)(ref lightColor)).G, (int)((Color)(ref lightColor)).B, 255);
	}
}
