using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DepthsAmber : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(999, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(180, 130, 75), Lang.GetItemName(999));
	}
}
