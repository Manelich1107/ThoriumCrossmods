using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class ZapDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		dust.frame.Width = 10;
		dust.frame.Height = 12;
		dust.velocity *= 0.25f;
		dust.noGravity = true;
		dust.alpha = 40;
		dust.noLight = true;
		dust.scale = 1.6f;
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
		dust.scale *= 0.9f;
		Lighting.AddLight(dust.position, 0.01f, 0.1f, 0.3f);
		if (dust.scale < 0.175f)
		{
			dust.active = false;
		}
		return false;
	}
}
