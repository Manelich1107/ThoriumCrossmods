using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class StoneColumn : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.BlockMergesWithMergeAllBlockOverride[((ModBlockType)this).Type] = false;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModBlockType)this).DustType = 1;
		((ModTile)this).AddMapEntry(new Color(140, 140, 140), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
