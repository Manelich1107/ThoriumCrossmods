using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class VoidHeartDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		dust.noGravity = true;
		dust.velocity *= 1.5f;
		dust.scale *= 1f;
		dust.frame = new Rectangle(0, 0, 8, 8);
		dust.fadeIn = 1f;
	}

	public override bool Update(Dust dust)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		dust.fadeIn -= 0.5f;
		if (dust.fadeIn < 0.8f)
		{
			dust.velocity *= 0.9f;
		}
		if (dust.fadeIn < 0.2f)
		{
			dust.scale *= 0.975f;
		}
		dust.position += dust.velocity;
		dust.rotation += dust.velocity.X * 0.15f;
		if (dust.scale < 0.1f)
		{
			dust.active = false;
		}
		return false;
	}
}
