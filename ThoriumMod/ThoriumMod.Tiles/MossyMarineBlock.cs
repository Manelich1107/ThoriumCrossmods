using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "MarineRockMossBare" })]
public class MossyMarineBlock : ModTile
{
	public override string Texture => ((ModTexturedType)ModContent.GetInstance<LeakyMossyMarineBlock>()).Texture;

	public override void SetStaticDefaults()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileBlendAll[((ModBlockType)this).Type] = true;
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 37;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(104, 160, 165), (LocalizedText)null);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
