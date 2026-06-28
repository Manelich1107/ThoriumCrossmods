using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles.BannerBlocks;

public abstract class BannerBlockTileBase : ModTile
{
	private Color trimColor = new Color(244, 207, 64);

	public abstract Color DustColor { get; }

	public abstract Color MapColor { get; }

	public sealed override void SetStaticDefaults()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AddMapEntry(MapColor, (LocalizedText)null);
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override void PostSetupTileMerge()
	{
		TileHelper.InheritMerge(((ModBlockType)this).Type, 38);
	}

	public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector((float)(i * 16), (float)(j * 16));
		int numDust = (fail ? 1 : 3);
		for (int k = 0; k < numDust; k++)
		{
			Dust.NewDust(position, 16, 16, 11, 0f, 0f, 0, Utils.NextBool(Main.rand, 10) ? trimColor : DustColor, 1f);
		}
	}
}
