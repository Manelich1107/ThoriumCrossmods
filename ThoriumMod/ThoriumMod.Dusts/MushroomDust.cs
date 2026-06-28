using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class MushroomDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		dust.frame.Width = 8;
		dust.frame.Height = 10;
		dust.velocity *= 0.1f;
		dust.noGravity = true;
		dust.noLight = true;
		dust.scale *= 1f;
		dust.fadeIn = 2f;
	}

	public override bool Update(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		dust.position += dust.velocity;
		dust.rotation += dust.velocity.X * 0.15f;
		dust.scale *= 0.99f;
		float light = 0.2f * dust.scale;
		Lighting.AddLight(dust.position, light, light, light);
		if (dust.scale < 0.25f)
		{
			dust.active = false;
		}
		return false;
	}
}
