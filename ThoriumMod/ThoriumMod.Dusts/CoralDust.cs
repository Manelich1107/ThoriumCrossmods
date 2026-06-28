using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class CoralDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		dust.frame = new Rectangle(0, Main.rand.Next(3) * 14, 14, 14);
		dust.velocity.Y = (float)Main.rand.Next(-10, 6) * 0.1f;
		dust.velocity.X *= 0.3f;
		dust.scale *= 0.95f;
	}

	public override bool MidUpdate(Dust dust)
	{
		dust.velocity.Y += 0.05f;
		return false;
	}
}
