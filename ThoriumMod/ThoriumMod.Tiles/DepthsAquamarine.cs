using System;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "DepthsOnyx", "PearlStone" })]
public class DepthsAquamarine : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(50, 200, 200), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.Aquamarine>()).DisplayName);
	}
}
