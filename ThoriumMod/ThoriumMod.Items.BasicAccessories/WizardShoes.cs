using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WizardShoes : ModItem
{
	public static readonly int MovementSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		if (Math.Abs(((Entity)player).velocity.X) > 2f)
		{
			player.GetThoriumPlayer().manaRegenPenaltyReduction += 0.25f;
			player.manaRegenBonus += 4;
			player.manaRegenDelayBonus += 2f;
		}
	}
}
