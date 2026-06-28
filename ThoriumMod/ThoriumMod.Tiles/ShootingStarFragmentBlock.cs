using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class ShootingStarFragmentBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 90;
		((ModTile)this).AddMapEntry(new Color(250, 100, 100), (LocalizedText)null);
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.65f;
		g = 0.47f;
		b = 0.5f;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
