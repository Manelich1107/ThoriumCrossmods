using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DepthsTopaz : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(180, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(160, 118, 58), Lang.GetItemName(180));
	}
}
