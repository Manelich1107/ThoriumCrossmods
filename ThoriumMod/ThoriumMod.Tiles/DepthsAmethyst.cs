using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DepthsAmethyst : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(181, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(140, 58, 166), Lang.GetItemName(181));
	}
}
