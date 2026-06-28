using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class LoggedDeadwood : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 22;
		((ModTile)this).AddMapEntry(new Color(105, 75, 55), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
