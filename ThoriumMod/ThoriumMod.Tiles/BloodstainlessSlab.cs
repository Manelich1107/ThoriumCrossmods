using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class BloodstainlessSlab : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 1;
		Main.tileBlockLight[((ModBlockType)this).Type] = true;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 191;
		((ModBlockType)this).HitSound = SoundID.Tink;
		((ModTile)this).AddMapEntry(new Color(50, 35, 50), (LocalizedText)null);
	}

	public override void PostSetupTileMerge()
	{
		TileHelper.InheritMerge(((ModBlockType)this).Type, 273);
	}
}
