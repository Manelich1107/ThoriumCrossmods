using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class LargeCoralVase : ModTile
{
	public const int StyleCount = 6;

	public override void SetStaticDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x1);
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.Origin = new Point16(0, 4);
		TileObjectData.newTile.Height = 5;
		TileObjectData.newTile.Width = 2;
		TileObjectData.newTile.CoordinateHeights = new int[5] { 16, 16, 16, 16, 16 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(200, 170, 125), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Placeable.LargeCoralVase>(), Array.Empty<int>());
		((ModBlockType)this).DustType = 225;
	}

	public override bool CanPlace(int i, int j)
	{
		Player player = Main.LocalPlayer;
		Item item = Main.LocalPlayer.HeldItem;
		if (Main.netMode != 2 && player.altFunctionUse == 2 && ((ModBlockType)this).Type == item.createTile && item.type == ModContent.ItemType<global::ThoriumMod.Items.Placeable.LargeCoralVase>())
		{
			return false;
		}
		return ((ModBlockType)this).CanPlace(i, j);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
