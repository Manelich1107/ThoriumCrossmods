using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ArcaneArmor;

public class FlightWingsTexture : EquipTexture
{
	public override bool WingUpdate(Player player, bool inUse)
	{
		int frameCount = 6;
		int speed;
		if (inUse || player.jump > 0)
		{
			speed = 4;
		}
		else if (((Entity)player).velocity.Y != 0f)
		{
			speed = ((!player.controlJump) ? 6 : 9);
		}
		else
		{
			speed = 0;
			player.wingFrame = 0;
		}
		if (speed > 0)
		{
			player.wingFrameCounter++;
			if (player.wingFrameCounter >= speed)
			{
				player.wingFrameCounter = 0;
				player.wingFrame++;
				if (player.wingFrame == 0 || player.wingFrame >= frameCount)
				{
					player.wingFrame = 1;
				}
			}
		}
		return true;
	}
}
