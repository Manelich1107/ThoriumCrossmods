using MacroBardHealer.Dusts;
using Macrocosm.Content.Tiles.Blocks.Terrain;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MacroBardHealer.Tiles;

public class AsclepiteOre : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Sets.Ore[((ModBlockType)this).Type] = true;
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 1000;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 975;
		Main.tileMergeDirt[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ChecksForMerge[((ModBlockType)this).Type] = true;
		Regolith.TileMerge[((ModBlockType)this).Type] = true;
		LocalizedText name = ((ModBlockType)this).CreateMapEntryName();
		((ModTile)this).AddMapEntry(new Color(66, 152, 216), name);
		((ModBlockType)this).DustType = ModContent.DustType<AsclepiteDust>();
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).MinPick = 225;
		((ModTile)this).MineResist = 5f;
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<Regolith>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
}
