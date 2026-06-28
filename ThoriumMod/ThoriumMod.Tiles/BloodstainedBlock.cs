using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class BloodstainedBlock : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModBlockType)this).DustType = 191;
		((ModTile)this).AddMapEntry(new Color(100, 85, 90), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
