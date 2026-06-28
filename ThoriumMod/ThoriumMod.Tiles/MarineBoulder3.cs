using Terraria;
using Terraria.DataStructures;

namespace ThoriumMod.Tiles;

public class MarineBoulder3 : MarineBoulder3Base
{
	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		if (!WorldGen.gen && Main.netMode != 1 && NPC.CountNPCS(359) < 6)
		{
			int spawnX = (i + 1) * 16 + 8;
			int spawnY = (j + 1) * 16;
			IEntitySource itemSource_FromTileBreak = WorldGen.GetItemSource_FromTileBreak(i, j);
			NPC.NewNPC(itemSource_FromTileBreak, spawnX + 10, spawnY, 359, 0, 0f, 0f, 0f, 0f, 255);
			NPC.NewNPC(itemSource_FromTileBreak, spawnX - 10, spawnY, 359, 0, 0f, 0f, 0f, 0f, 255);
		}
	}
}
