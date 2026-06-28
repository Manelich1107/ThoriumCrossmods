using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class MarineBoulder1Base : ModTile
{
	public override string Texture => "ThoriumMod/Tiles/MarineBoulder1";

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(124, 158, 185), (LocalizedText)null);
		((ModBlockType)this).DustType = 37;
		((ModBlockType)this).HitSound = SoundID.Dig;
		SafeSetStaticDefaults();
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 10 : 3);
	}
}
