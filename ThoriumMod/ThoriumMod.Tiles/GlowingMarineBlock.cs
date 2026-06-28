using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "MarineRockPlatchest" })]
public class GlowingMarineBlock : AquaticDepthsTileBase
{
	public override bool RandomFillLiquidColumn => false;

	public override void SafeSetStaticDefaults()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileBlendAll[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModTile)this).MineResist = 0.85f;
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 37;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(104, 138, 165), (LocalizedText)null);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<MarineBlock>(), Array.Empty<int>());
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.1f;
		g = 0.2f;
		b = 0.6f;
	}
}
