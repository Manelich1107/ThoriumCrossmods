using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class AstroturfTileBase : ModTile
{
	public abstract int GrassTileType { get; }

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Conversion.MergesWithDirtInASpecialWay[((ModBlockType)this).Type] = true;
		Sets.Grass[((ModBlockType)this).Type] = true;
		Sets.ChecksForMerge[((ModBlockType)this).Type] = true;
		Sets.CanBeDugByShovel[((ModBlockType)this).Type] = true;
		SafeSetStaticDefaults();
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = 3;
	}

	public override void RandomUpdate(int i, int j)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!Utils.NextBool(WorldGen.genRand, 3))
		{
			return;
		}
		int yAbove = j - 1;
		Tile tile = ((Tilemap)(ref Main.tile))[i, yAbove];
		if (!((Tile)(ref tile)).HasTile)
		{
			int grass = GrassTileType;
			int choiceMax = 1;
			TileObjectData data = TileObjectData.GetTileData(grass, 0, 0);
			if (data != null)
			{
				choiceMax = data.RandomStyleRange;
			}
			int choice = WorldGen.genRand.Next(choiceMax);
			WorldGen.PlaceObject(i, yAbove, grass, true, choice, 0, -1, -1);
			if (((Tile)(ref tile)).TileType == grass && Main.netMode == 2)
			{
				NetMessage.SendObjectPlacement(-1, i, j, grass, choice, 0, -1, -1);
			}
		}
	}
}
