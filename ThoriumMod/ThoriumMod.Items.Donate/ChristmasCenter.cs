using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "HolidayGreeting" })]
public class ChristmasCenter : SeasonToggleItemBase
{
	public override int PrimaryIngredientType => 593;

	public override int CreateTile => ModContent.TileType<global::ThoriumMod.Tiles.ChristmasCenter>();

	public override Recipe GetRecipe()
	{
		return ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleHolidaysGreeting, ((ModItem)this).Type);
	}
}
