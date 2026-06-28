using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class AquaiteBare : ModTile
{
	public override string Texture => ((ModTexturedType)ModContent.GetInstance<Aquaite>()).Texture;

	public override void SetStaticDefaults()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Sets.Ore[((ModBlockType)this).Type] = true;
		TileHelper.MergeTwoWay(((ModBlockType)this).Type, ModContent.TileType<Aquaite>());
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 290;
		((ModTile)this).MineResist = 1.5f;
		((ModTile)this).MinPick = 65;
		((ModBlockType)this).DustType = 59;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(0, 130, 255), ((ModBlockType)ModContent.GetInstance<Aquaite>()).CreateMapEntryName());
	}
}
