using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Steel;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "Wynebgwrthucher" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class Prydwen : ThoriumItem
{
	public static readonly int Heal = 4;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Heal });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 50, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accReducedKnockback = true;
		thoriumPlayer.accPrydwen = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BlacksmithsBarrier>(), 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 15);
		obj.AddIngredient(1225, 10);
		obj.AddTile(114);
		obj.Register();
	}
}
