using Terraria;

namespace ThoriumMod.Tiles;

public abstract class DumboOctopusCageBase : AnimalCage4x3Base
{
	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frameCounter++;
		if (frameCounter > 8 + Main.rand.Next(0, 2))
		{
			frame++;
			if (frame >= 5)
			{
				frame = 0;
			}
			frameCounter = 0;
		}
	}
}
