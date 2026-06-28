using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "DragonTalonNecklace" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HemogoblinSharkToothNecklace : ModItem
{
	public static readonly int ArmorPenetration = 12;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { ArmorPenetration });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetArmorPenetration(DamageClass.Generic) += ArmorPenetration;
	}
}
