using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.Tiles;

public class BloodSplatterTile : ModTile
{
	public static readonly int StyleCount = 5;

	public override void SetStaticDefaults()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.FramesOnKillWall[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
		TileObjectData.newTile.Height = 4;
		TileObjectData.newTile.Width = 6;
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.Origin = new Point16(3, 1);
		TileObjectData.newTile.CoordinateHeights = new int[4] { 16, 16, 16, 16 };
		TileObjectData.newTile.RandomStyleRange = StyleCount;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModBlockType)this).DustType = 5;
		((ModTile)this).AddMapEntry(new Color(175, 135, 125), ((ModBlockType)this).CreateMapEntryName());
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<Blood>(), Array.Empty<int>());
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = 10;
	}
}
