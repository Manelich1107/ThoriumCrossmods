using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public class DepthsDiamond : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(182, Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(125, 191, 197), Lang.GetItemName(182));
	}
}
