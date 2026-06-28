using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MurkyCatalyst : ModItem
{
	private static readonly int MaxMana = 20;

	public static readonly int CastsRequired = 6;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MaxMana });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.statManaMax2 += MaxMana;
		player.GetThoriumPlayer().accMurkyCatalyst = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TideStone>(), 1);
		obj.AddIngredient(ModContent.ItemType<SmotheringBand>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
