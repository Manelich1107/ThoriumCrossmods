using Terraria.ModLoader;

namespace ThoriumMod.Backgrounds;

public class AquaticDepthsSurfaceBgStyle : ModSurfaceBackgroundStyle
{
	public override int ChooseFarTexture()
	{
		return BackgroundTextureLoader.GetBackgroundSlot("ThoriumMod/Backgrounds/AquaticDepthsSurfaceFar");
	}

	public override int ChooseMiddleTexture()
	{
		return BackgroundTextureLoader.GetBackgroundSlot("ThoriumMod/Backgrounds/AquaticDepthsSurfaceMid");
	}

	public override int ChooseCloseTexture(ref float scale, ref double parallax, ref float a, ref float b)
	{
		return BackgroundTextureLoader.GetBackgroundSlot("ThoriumMod/Backgrounds/AquaticDepthsSurfaceClose");
	}

	public override void ModifyFarFades(float[] fades, float transitionSpeed)
	{
		for (int i = 0; i < fades.Length; i++)
		{
			if (i == ((ModBackgroundStyle)this).Slot)
			{
				fades[i] += transitionSpeed;
				if (fades[i] > 1f)
				{
					fades[i] = 1f;
				}
			}
			else
			{
				fades[i] -= transitionSpeed;
				if (fades[i] < 0f)
				{
					fades[i] = 0f;
				}
			}
		}
	}
}
