using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class MarkedGraveTileTrue : MarkedGraveTileTrueBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.CanDropFromRightClick[((ModBlockType)this).Type] = true;
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<SpiritsGrace>(), Array.Empty<int>());
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconID = ModContent.ItemType<SpiritsGrace>();
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}
}
