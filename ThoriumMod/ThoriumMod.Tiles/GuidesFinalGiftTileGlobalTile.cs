using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class GuidesFinalGiftTileGlobalTile : GlobalTile
{
	public override int[] AdjTiles(int type)
	{
		if (type == ModContent.TileType<GuidesFinalGiftTile>())
		{
			Main.LocalPlayer.alchemyTable = true;
		}
		return ((GlobalTile)this).AdjTiles(type);
	}
}
