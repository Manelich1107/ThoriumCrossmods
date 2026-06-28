using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Dusts;

public class MusicDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
		dust.frame.Width = (dust.frame.Height = 10);
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Color color = dust.color;
		((Color)(ref color)).A = (byte)(255 - dust.alpha);
		return color;
	}

	public override bool Update(Dust dust)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		dust.velocity *= 0.91f;
		dust.position += dust.velocity;
		if (!dust.noGravity)
		{
			dust.position += ((Entity)Main.LocalPlayer).velocity * (((Entity)Main.LocalPlayer).wet ? 0.5f : 1f);
		}
		if (((Vector2)(ref dust.velocity)).Length() < 0.1f)
		{
			dust.active = false;
		}
		return false;
	}
}
