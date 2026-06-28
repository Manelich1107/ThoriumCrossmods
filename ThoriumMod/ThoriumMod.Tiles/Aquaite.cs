using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

public class Aquaite : AquaticDepthsOreBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 290;
		((ModTile)this).MineResist = 1.15f;
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 59;
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Depths.Aquaite>(), Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(0, 130, 255), ((ModBlockType)this).CreateMapEntryName());
	}

	public override bool CanExplode(int i, int j)
	{
		return Main.hardMode;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.05f;
		g = 0.1f;
		b = 0.25f;
	}
}
