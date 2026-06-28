using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class SoulForge : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.CoordinateHeights = new int[3] { 18, 18, 18 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(0, 102, 255), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.SoulForge>()).DisplayName);
		((ModBlockType)this).DustType = 15;
		((ModTile)this).AnimationFrameHeight = 60;
		((ModTile)this).AdjTiles = new int[3] { 133, 17, 77 };
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 54)
		{
			r = 0.2f;
			g = 0.2f;
			b = 0.9f;
		}
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = Main.tileFrame[96];
		frameCounter = Main.tileFrameCounter[96];
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
