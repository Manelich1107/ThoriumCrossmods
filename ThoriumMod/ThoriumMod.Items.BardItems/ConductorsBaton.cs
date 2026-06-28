using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ConductorsBaton : BardItem
{
	public static readonly int InspirationRegeneration = 5;

	public static readonly int CombinedDamage = 20;

	public static readonly int CooldownSeconds = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { InspirationRegeneration, CombinedDamage, CooldownSeconds });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().inspirationRegenBonus += (float)InspirationRegeneration / 100f;
		player.GetThoriumPlayer().accConductorStickBard = true;
	}
}
