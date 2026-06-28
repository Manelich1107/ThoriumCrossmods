using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Walls;

namespace ThoriumMod.Items.Placeable;

[LegacyName(new string[] { "DepthWall" })]
public class LeakyMarineWall : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.DisableAutomaticPlaceableDrop[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToPlaceableWall(ModContent.WallType<global::ThoriumMod.Walls.MarineWall>());
	}
}
