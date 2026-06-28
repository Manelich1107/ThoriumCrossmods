using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PacifistNecklace : ThoriumItem
{
	public static readonly int BonusHealing = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.OutOfCombat)
		{
			thoriumPlayer.healBonus += BonusHealing;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 6);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 2);
		obj.AddIngredient(85, 2);
		obj.AddTile(18);
		obj.Register();
	}
}
