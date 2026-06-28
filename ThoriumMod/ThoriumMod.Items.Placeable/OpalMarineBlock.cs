using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class OpalMarineBlock : MarineGemBlockBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<global::ThoriumMod.Items.Misc.Opal>();

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<DepthsOpal>();
	}
}
