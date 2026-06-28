using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "HalloweenSpirit" })]
public class HalloweenCenter : SeasonToggleItemBase
{
	public override int PrimaryIngredientType => 1725;

	public override int CreateTile => ModContent.TileType<global::ThoriumMod.Tiles.HalloweenCenter>();

	public override Recipe GetRecipe()
	{
		return ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleHalloweenSpirit, ((ModItem)this).Type);
	}
}
