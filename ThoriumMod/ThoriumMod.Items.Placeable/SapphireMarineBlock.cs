using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class SapphireMarineBlock : MarineGemBlockBase
{
	public override int PrimaryIngredientType => 177;

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<DepthsSapphire>();
	}
}
