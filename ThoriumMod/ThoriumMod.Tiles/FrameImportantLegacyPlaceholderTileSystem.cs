using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class FrameImportantLegacyPlaceholderTileSystem : ModSystem
{
	private static Dictionary<int, int> map;

	public static void AddToMap(int from, int to)
	{
		map[from] = to;
	}

	public override void OnModLoad()
	{
		map = new Dictionary<int, int>();
	}

	public override void OnModUnload()
	{
		map = null;
	}

	public override void PostWorldLoad()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.maxTilesX; i++)
		{
			for (int j = 0; j < Main.maxTilesY; j++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[i, j];
				if (((Tile)(ref tile)).HasTile && map.TryGetValue(((Tile)(ref tile)).TileType, out var newType))
				{
					((Tile)(ref tile)).TileType = (ushort)newType;
				}
			}
		}
	}
}
