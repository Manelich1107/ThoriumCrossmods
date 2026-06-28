using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class CutSandstoneBlockSlab : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 32;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(223, 220, 143), (LocalizedText)null);
		CutSandstoneBlock.CommonSandstoneMerge(((ModBlockType)this).Type);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
