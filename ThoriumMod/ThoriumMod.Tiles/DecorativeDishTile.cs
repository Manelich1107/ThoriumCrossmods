using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class DecorativeDishTile : ModTile
{
	public const int StyleCount = 24;

	public override void SetStaticDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.StyleWrapLimit = 111;
		TileObjectData.newTile.Origin = new Point16(1, 1);
		TileObjectData.newTile.Height = 2;
		TileObjectData.newTile.Width = 2;
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(200, 170, 125), ((ModItem)ModContent.GetInstance<DecorativeDish>()).DisplayName);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<DecorativeDish>(), Array.Empty<int>());
		((ModBlockType)this).DustType = 1;
	}

	public override bool CanPlace(int i, int j)
	{
		Player player = Main.LocalPlayer;
		Item item = Main.LocalPlayer.HeldItem;
		if (Main.netMode != 2 && player.altFunctionUse == 2 && ((ModBlockType)this).Type == item.createTile && item.type == ModContent.ItemType<DecorativeDish>())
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
