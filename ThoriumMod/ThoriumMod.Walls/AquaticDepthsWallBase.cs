using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Walls;

public abstract class AquaticDepthsWallBase : ModWall
{
	public virtual bool RandomFillLiquidSquare => true;

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeRandomUpdate(int i, int j)
	{
	}

	public sealed override void RandomUpdate(int i, int j)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		SafeRandomUpdate(i, j);
		if (!RandomFillLiquidSquare)
		{
			return;
		}
		for (int x = -1; x < 2; x++)
		{
			for (int y = -2; y < 1; y++)
			{
				int tileX = i + x;
				int tileY = j + y;
				if (y == -2 && WorldGen.InWorld(tileX, tileY + 1, 0))
				{
					Tile tile = ((Tilemap)(ref Main.tile))[tileX, tileY + 1];
					if (((Tile)(ref tile)).HasTile && Main.tileSolid[((Tile)(ref tile)).TileType])
					{
						continue;
					}
				}
				TileHelper.FillLiquid(tileX, tileY, 0);
			}
		}
	}
}
