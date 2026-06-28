using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class GemTreeSaplingTileBase : ModTile
{
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.Width = 1;
		TileObjectData.newTile.Height = 2;
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)1, TileObjectData.newTile.Width, 0);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.AnchorValidTiles = new int[14]
		{
			1, 25, 117, 203, 539, 182, 180, 179, 381, 183,
			181, 534, 536, 539
		};
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.DrawFlipHorizontal = true;
		TileObjectData.newTile.WaterPlacement = (LiquidPlacement)1;
		TileObjectData.newTile.RandomStyleRange = 3;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		Sets.CommonSapling[((ModBlockType)this).Type] = true;
		((ModTile)this).AdjTiles = new int[1] { 20 };
		((ModTile)this).AddMapEntry(new Color(127, 127, 127), Language.GetText("MapObject.Sapling"));
		SafeSetStaticDefaults();
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override void RandomUpdate(int i, int j)
	{
		if (Utils.NextBool(WorldGen.genRand, 20))
		{
			bool isPlayerNear = WorldGen.PlayerLOS(i, j);
			if (WorldGen.GrowTree(i, j) && isPlayerNear)
			{
				WorldGen.TreeGrowFXCheck(i, j);
			}
		}
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects effects)
	{
		if (i % 2 == 1)
		{
			effects = (SpriteEffects)1;
		}
	}
}
