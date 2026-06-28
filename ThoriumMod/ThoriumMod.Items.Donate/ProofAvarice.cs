using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ProofAvarice : ThoriumItem
{
	public static readonly int DamageTaken = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DamageTaken });

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.defense = 9;
	}

	public override void UpdateEquip(Player player)
	{
		player.endurance -= (float)DamageTaken / 100f;
		player.GetThoriumPlayer().avarice = true;
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		base.ModifyTooltips(tooltips);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		modPlayer.AddCoinTooltip(tooltips, modPlayer.avariceMoney);
	}
}
