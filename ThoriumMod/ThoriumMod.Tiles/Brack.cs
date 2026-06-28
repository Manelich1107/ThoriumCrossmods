using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class Brack : AquaticDepthsTileBase
{
	public override bool RandomFillLiquidColumn => false;

	public override void SafeSetStaticDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.CanBeDugByShovel[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 37;
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<BrackishClump>(), Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(100, 115, 125), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
