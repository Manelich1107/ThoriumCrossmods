using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DepthsRuby : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(178, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(196, 96, 114), Lang.GetItemName(178));
	}
}
