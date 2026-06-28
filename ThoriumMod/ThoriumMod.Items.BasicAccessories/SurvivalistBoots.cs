using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SurvivalistBoots : ModItem
{
	public static readonly int MovementSpeed = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		if (Math.Abs(((Entity)player).velocity.X) > 2f)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			thoriumPlayer.lifeRegenPenaltyReduction += 0.1f;
			player.lifeRegen += 2;
			player.lifeRegenTime += 1f;
			thoriumPlayer.manaRegenPenaltyReduction += 0.1f;
			player.manaRegenBonus += 2;
			player.manaRegenDelayBonus += 1f;
			thoriumPlayer.inspirationRegenBonus += 0.03f;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<WizardShoes>(), 1);
		obj.AddIngredient(ModContent.ItemType<HealthyBoots>(), 1);
		obj.AddIngredient(ModContent.ItemType<MarchingBoots>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
