using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.EarlyMagic;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TideStone : ModItem
{
	private static readonly int MaxMana = 20;

	public static readonly int ManaRecovery = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxMana, ManaRecovery });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.statManaMax2 += MaxMana;
		player.GetThoriumPlayer().accTideStone = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ManaBauble>(), 1);
		obj.AddIngredient(ModContent.ItemType<DepthScale>(), 8);
		obj.AddTile(26);
		obj.Register();
	}
}
