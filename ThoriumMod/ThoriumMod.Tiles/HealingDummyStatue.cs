using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.ZRemoved;

namespace ThoriumMod.Tiles;

public class HealingDummyStatue : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(174, 129, 92), (LocalizedText)null);
		((ModBlockType)this).DustType = 1;
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.ZRemoved.HealingDummyStatue>(), Array.Empty<int>());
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
