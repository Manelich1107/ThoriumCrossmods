using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;

namespace ThoriumMod.Tiles;

public class SmoothCoal : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Sets.Ore[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 281;
		((ModBlockType)this).DustType = 1;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(40, 40, 40), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Darksteel.SmoothCoal>()).DisplayName);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
