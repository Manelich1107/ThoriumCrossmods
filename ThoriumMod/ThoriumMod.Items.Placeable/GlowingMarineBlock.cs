using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class GlowingMarineBlock : MarineGemBlockBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<global::ThoriumMod.Items.Depths.Aquaite>();

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<global::ThoriumMod.Tiles.GlowingMarineBlock>();
	}
}
