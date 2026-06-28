using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class SynthPlatinum : AquaticDepthsOreBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 270;
		((ModBlockType)this).DustType = 11;
		((ModTile)this).RegisterItemDrop(702, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(210, 210, 210), Language.GetText("MapObject.Platinum"));
	}
}
