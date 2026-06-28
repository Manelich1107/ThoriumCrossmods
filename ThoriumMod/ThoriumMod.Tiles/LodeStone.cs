using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class LodeStone : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Sets.Ore[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 660;
		((ModTile)this).MinPick = 110;
		((ModTile)this).MineResist = 1.5f;
		((ModBlockType)this).DustType = 9;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(150, 95, 75), ((ModBlockType)this).CreateMapEntryName());
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.11f;
		g = 0.09f;
		b = 0.07f;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 9 : 3);
	}
}
