using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class NuclearDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity *= 0.25f;
		dust.noGravity = true;
		dust.alpha = 50;
		dust.noLight = true;
		dust.scale = 0.225f;
	}

	public override bool Update(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		dust.position += dust.velocity;
		dust.rotation += dust.velocity.X * 0.5f;
		dust.scale *= 0.8f;
		Lighting.AddLight(dust.position, 0.01f, 0.2f, 0.2f);
		if (dust.scale < 0.14f)
		{
			dust.active = false;
		}
		return false;
	}
}
