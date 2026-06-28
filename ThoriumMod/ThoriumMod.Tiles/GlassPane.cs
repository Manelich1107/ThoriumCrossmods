using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class GlassPane : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Main.tileLargeFrames[((ModBlockType)this).Type] = 1;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		Sets.DrawsWalls[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = 13;
		((ModTile)this).AddMapEntry(new Color(200, 246, 254), (LocalizedText)null);
	}

	public override void PostSetupTileMerge()
	{
		TileHelper.InheritMerge(((ModBlockType)this).Type, 54);
	}

	public override bool KillSound(int i, int j, bool fail)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!fail)
		{
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)(new Vector2((float)i, (float)j) * 16f), (SoundUpdateCallback)null);
			return false;
		}
		return ((ModBlockType)this).KillSound(i, j, fail);
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
