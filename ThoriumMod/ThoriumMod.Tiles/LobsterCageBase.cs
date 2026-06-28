using Terraria;

namespace ThoriumMod.Tiles;

public abstract class LobsterCageBase : AnimalCage6x3Base
{
	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (frame == 0 || frame == 7)
		{
			frameCounter++;
			if (frameCounter <= Main.rand.Next(30, 3600))
			{
				return;
			}
			if (frame == 7)
			{
				frame = 0;
			}
			else if (Utils.NextBool(Main.rand, 3))
			{
				if (Utils.NextBool(Main.rand, 7))
				{
					frame = 1;
				}
				else if (Utils.NextBool(Main.rand, 4))
				{
					frame = 8;
				}
				else if (Utils.NextBool(Main.rand, 3))
				{
					frame = 7;
				}
				else
				{
					frame = 14;
				}
			}
			frameCounter = 0;
		}
		else if (frame >= 1 && frame <= 2)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame++;
			}
		}
		else if (frame >= 8 && frame <= 10)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame++;
			}
		}
		else if (frame == 11)
		{
			frameCounter++;
			if (frameCounter > Main.rand.Next(45, 5400))
			{
				if (Utils.NextBool(Main.rand, 6))
				{
					frame = 12;
				}
				frameCounter = 0;
			}
		}
		else if (frame >= 12 && frame <= 13)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame++;
				if (frame > 13)
				{
					frame = 0;
				}
			}
		}
		else if (frame >= 14 && frame <= 15)
		{
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
				if (frame > 15)
				{
					frame = 14;
				}
				if (Utils.NextBool(Main.rand, 5))
				{
					frame = 0;
				}
			}
		}
		else if (frame == 4 || frame == 3)
		{
			frameCounter++;
			if (frameCounter <= Main.rand.Next(30, 3600))
			{
				return;
			}
			if (frame == 3)
			{
				frame = 4;
			}
			else if (Utils.NextBool(Main.rand, 3))
			{
				if (Utils.NextBool(Main.rand, 5))
				{
					frame = 5;
				}
				else if (Utils.NextBool(Main.rand, 3))
				{
					frame = 3;
				}
				else
				{
					frame = 16;
				}
			}
			frameCounter = 0;
		}
		else if (frame >= 5 && frame <= 6)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frameCounter = 0;
				frame++;
				if (frame > 7)
				{
					frame = 0;
				}
			}
		}
		else
		{
			if (frame < 16 || frame > 17)
			{
				return;
			}
			frameCounter++;
			if (frameCounter >= 5)
			{
				frameCounter = 0;
				frame++;
				if (frame > 17)
				{
					frame = 16;
				}
				if (Utils.NextBool(Main.rand, 5))
				{
					frame = 4;
				}
			}
		}
	}
}
