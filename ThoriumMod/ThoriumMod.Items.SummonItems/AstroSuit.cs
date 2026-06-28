using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.SummonItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AstroSuit : ModItem
{
	private static readonly int MaxSentries = 1;

	private static readonly int MaxMinions = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxSentries, MaxMinions });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 5;
	}

	public override void UpdateEquip(Player player)
	{
		player.maxTurrets += MaxSentries;
		player.maxMinions += MaxMinions;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(117, 20);
		obj.AddTile(16);
		obj.Register();
	}
}
