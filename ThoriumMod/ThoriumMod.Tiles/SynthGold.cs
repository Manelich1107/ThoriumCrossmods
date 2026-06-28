using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SynthGold : AquaticDepthsOreBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 260;
		((ModBlockType)this).DustType = 10;
		((ModTile)this).RegisterItemDrop(13, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(204, 204, 0), Language.GetText("MapObject.Gold"));
	}
}
