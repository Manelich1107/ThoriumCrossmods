using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class MusicNoteStatue : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(144, 148, 144), (LocalizedText)null);
		((ModBlockType)this).DustType = 11;
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Placeable.MusicNoteStatue>(), Array.Empty<int>());
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconText = "Obsoleted, place it again";
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconID = -1;
		localPlayer.cursorItemIconEnabled = true;
	}
}
