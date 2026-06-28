using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.SummonItems;

public class MoraleBanner : BannerItemBase
{
	public static readonly int Heal = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Heal });

	public override int BannerType => 3;

	public override int PrimaryIngredientType => 621;
}
