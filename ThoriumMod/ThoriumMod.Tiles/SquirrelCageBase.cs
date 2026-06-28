using Terraria;

namespace ThoriumMod.Tiles;

public abstract class SquirrelCageBase : AnimalCage6x3Base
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
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
			}
			if (frame > 3)
			{
				if (Utils.NextBool(Main.rand, 5))
				{
					frame = 0;
				}
				else
				{
					frame = 2;
				}
			}
		}
		else if (frame >= 4 && frame <= 8)
		{
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
			}
		}
		else if (frame == 9)
		{
			frameCounter++;
			if (frameCounter <= Main.rand.Next(30, 900))
			{
				return;
			}
			if (!Utils.NextBool(Main.rand, 3))
			{
				int num2 = Main.rand.Next(7);
				if (num2 == 0)
				{
					frame = 13;
				}
				else if (num2 <= 2)
				{
					frame = 11;
				}
				else
				{
					frame = 10;
				}
			}
			frameCounter = 0;
		}
		else if (frame == 10)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame = 9;
			}
		}
		else if (frame == 11 || frame == 12)
		{
			frameCounter++;
			if (frameCounter < 5)
			{
				return;
			}
			frame++;
			if (frame > 12)
			{
				if (!Utils.NextBool(Main.rand, 5))
				{
					frame = 11;
				}
				else
				{
					frame = 9;
				}
			}
			frameCounter = 0;
		}
		else if (frame >= 13)
		{
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
			}
			if (frame > 17)
			{
				frame = 0;
			}
		}
	}
}
