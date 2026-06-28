using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Depths;

[LegacyName(new string[] { "MarineRockMoss" })]
public class MossyMarineBlock : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Item.type] = ModContent.ItemType<global::ThoriumMod.Items.Placeable.LeakyMossyMarineBlock>();
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableTile(ModContent.TileType<global::ThoriumMod.Tiles.MossyMarineBlock>(), 0);
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
	}
}
