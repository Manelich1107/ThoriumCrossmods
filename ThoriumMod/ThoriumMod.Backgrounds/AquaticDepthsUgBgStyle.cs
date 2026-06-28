using Terraria.ModLoader;

namespace ThoriumMod.Backgrounds;

public class AquaticDepthsUgBgStyle : ModUndergroundBackgroundStyle
{
	public override void FillTextureArray(int[] textureSlots)
	{
		for (int i = 0; i < 4; i++)
		{
			textureSlots[i] = BackgroundTextureLoader.GetBackgroundSlot("ThoriumMod/Backgrounds/AquaticDepthsUG" + i);
		}
	}
}
