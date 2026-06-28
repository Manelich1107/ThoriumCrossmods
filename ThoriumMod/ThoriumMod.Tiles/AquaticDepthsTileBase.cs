using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public abstract class AquaticDepthsTileBase : ModTile
{
	public static readonly int FillLiquidMaxHeightCheck = 50;

	public static HashSet<int> ADTiles { get; private set; }

	public virtual bool RandomFillLiquidColumn => true;

	public virtual bool KillFillLiquid => true;

	public override void Load()
	{
		if (ADTiles == null)
		{
			ADTiles = new HashSet<int>();
		}
	}

	public override void Unload()
	{
		ADTiles = null;
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		((ModBlockType)this).VanillaFallbackOnModDeletion = 1;
		ADTiles.Add(((ModBlockType)this).Type);
		SafeSetStaticDefaults();
	}

	public virtual void SafeRandomUpdate(int i, int j)
	{
	}

	public sealed override void RandomUpdate(int i, int j)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SafeRandomUpdate(i, j);
		if (!RandomFillLiquidColumn)
		{
			return;
		}
		int maxHeightCheck = FillLiquidMaxHeightCheck;
		int floorY = j;
		while (floorY < j + maxHeightCheck)
		{
			floorY++;
			Tile tile = ((Tilemap)(ref Main.tile))[i, floorY];
			if (!((Tile)(ref tile)).HasTile)
			{
				continue;
			}
			if (ADTiles.Contains(((Tile)(ref tile)).TileType))
			{
				for (byte k = 1; k < 1 + Math.Min(10, floorY - j); k++)
				{
					TileHelper.FillLiquid(i, j + k, 0);
				}
				break;
			}
			if (Main.tileSolid[((Tile)(ref tile)).TileType])
			{
				break;
			}
		}
	}

	public virtual void SafeKillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
	}

	public sealed override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		SafeKillTile(i, j, ref fail, ref effectOnly, ref noItem);
		if (!fail && KillFillLiquid && Main.netMode != 1)
		{
			TileHelper.FillLiquid(i, j, 0);
		}
	}
}
