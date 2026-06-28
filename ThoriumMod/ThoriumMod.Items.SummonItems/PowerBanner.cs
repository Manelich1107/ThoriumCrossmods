using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;

namespace ThoriumMod.Items.SummonItems;

public class PowerBanner : BannerItemBase
{
	public override int BannerType => 4;

	public override int PrimaryIngredientType => 620;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BannerPower.Damage });
}
