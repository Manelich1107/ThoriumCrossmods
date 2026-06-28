using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "BrackBare" })]
public class BrackishClumpTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.CanBeDugByShovel[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 37;
		((ModTile)this).AddMapEntry(new Color(100, 115, 125), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
