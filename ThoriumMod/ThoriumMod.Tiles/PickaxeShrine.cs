using System;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class PickaxeShrine : PickaxeShrineBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<EnchantedPickaxe>(), Array.Empty<int>());
	}
}
