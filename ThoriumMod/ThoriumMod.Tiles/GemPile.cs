using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Tiles;

public class GemPile : GemPileBase
{
	public override void SafeSetStaticDefaults()
	{
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Opal>(), new int[1]);
		((ModTile)this).RegisterItemDrop(ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>(), new int[1] { 1 });
	}
}
