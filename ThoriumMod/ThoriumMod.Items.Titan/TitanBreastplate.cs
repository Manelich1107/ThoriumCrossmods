using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Titan;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanBreastplate : ModItem
{
	public static readonly int CritChance = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { CritChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 42, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetThoriumPlayer();
		player.GetCritChance(DamageClass.Generic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TitanicBar>(), 18);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
