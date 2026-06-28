using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Placeable;

public class AquamarineMarineBlock : MarineGemBlockBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<global::ThoriumMod.Items.Misc.Aquamarine>();

	public override void SafeSetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.createTile = ModContent.TileType<DepthsAquamarine>();
	}
}
