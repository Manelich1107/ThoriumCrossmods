using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class HauntedSpookyWood : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.BlockMergesWithMergeAllBlockOverride[((ModBlockType)this).Type] = false;
		((ModBlockType)this).DustType = 191;
		((ModTile)this).AddMapEntry(new Color(57, 48, 97), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
