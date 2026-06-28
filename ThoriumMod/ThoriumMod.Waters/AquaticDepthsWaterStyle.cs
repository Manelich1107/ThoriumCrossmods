using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Waters;

public class AquaticDepthsWaterStyle : ModWaterStyle
{
	public override int ChooseWaterfallStyle()
	{
		return ((ModWaterfallStyle)ModContent.GetInstance<AquaticDepthsWaterfallStyle>()).Slot;
	}

	public override int GetSplashDust()
	{
		return ModContent.DustType<AquaticDepthsWaterSplash>();
	}

	public override int GetDropletGore()
	{
		return ((ModType)this).Mod.Find<ModGore>("AquaticDepthsDroplet").Type;
	}

	public override void LightColorMultiplier(ref float r, ref float g, ref float b)
	{
		r = 1f;
		g = 1f;
		b = 1f;
	}

	public override Color BiomeHairColor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.Blue;
	}
}
