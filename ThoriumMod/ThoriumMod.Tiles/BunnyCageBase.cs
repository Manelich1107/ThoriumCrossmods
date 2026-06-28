using Terraria;

namespace ThoriumMod.Tiles;

public abstract class BunnyCageBase : AnimalCage6x3Base
{
	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (frame == 0)
		{
			frameCounter++;
			if (frameCounter <= Main.rand.Next(30, 900))
			{
				return;
			}
			if (!Utils.NextBool(Main.rand, 3))
			{
				int num = Main.rand.Next(7);
				if (num == 0)
				{
					frame = 4;
				}
				else if (num <= 2)
				{
					frame = 2;
				}
				else
				{
					frame = 1;
				}
			}
			frameCounter = 0;
		}
		else if (frame == 1)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame = 0;
			}
		}
		else if (frame >= 2 && frame <= 3)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame++;
			}
			if (frame > 3)
			{
				frame = 0;
			}
		}
		else if (frame >= 4 && frame <= 10)
		{
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
			}
		}
		else if (frame == 11)
		{
			frameCounter++;
			if (frameCounter <= Main.rand.Next(30, 900))
			{
				return;
			}
			if (!Utils.NextBool(Main.rand, 3))
			{
				if (Utils.NextBool(Main.rand, 7))
				{
					frame = 13;
				}
				else
				{
					frame = 12;
				}
			}
			frameCounter = 0;
		}
		else if (frame == 12)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame = 11;
			}
		}
		else if (frame >= 13)
		{
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
			}
			if (frame > 21)
			{
				frame = 0;
			}
		}
	}
}
