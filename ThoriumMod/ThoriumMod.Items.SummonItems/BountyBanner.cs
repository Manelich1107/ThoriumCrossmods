using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class BountyBanner : BannerItemBase
{
	public override int BannerType => 5;

	public override bool PrimaryIngredientException => true;

	public override void VerySafeSetDefaults()
	{
		((ModItem)this).Item.mana = 15;
		((ModItem)this).Item.rare = 6;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		modPlayer.AddCoinTooltip(list, modPlayer.summonerBountyBannerMoney);
	}
}
