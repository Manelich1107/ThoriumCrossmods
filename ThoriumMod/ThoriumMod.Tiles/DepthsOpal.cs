using System;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class DepthsOpal : AquaticDepthsGemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.SafeSetStaticDefaults();
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Opal>(), Array.Empty<int>());
		((ModTile)this).AddMapEntry(new Color(255, 102, 255), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.Opal>()).DisplayName);
	}
}
