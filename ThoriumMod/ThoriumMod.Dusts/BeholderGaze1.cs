using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class BeholderGaze1 : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity *= 0.4f;
		dust.noGravity = true;
		dust.noLight = true;
		dust.scale *= 1f;
	}

	public override bool Update(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		dust.position += dust.velocity;
		dust.rotation += dust.velocity.X * 0.15f;
		dust.scale *= 0.99f;
		Lighting.AddLight(dust.position, 0.9f, 0.2f, 0.2f);
		if (dust.scale < 0.5f)
		{
			dust.active = false;
		}
		return false;
	}
}
