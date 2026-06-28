using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class MossyPlatinumOre : MarineGemBlockBase
{
	public override int PrimaryIngredientType => 702;

	public override int PrimaryIngredientType2 => ModContent.ItemType<global::ThoriumMod.Items.Depths.MossyMarineBlock>();

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<SynthPlatinum>();
	}
}
