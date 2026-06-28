using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Geode;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GeodeChestplate : ModItem
{
	public static readonly float PickSpeed = 15f;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { PickSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 40, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 13;
	}

	public override void UpdateEquip(Player player)
	{
		player.pickSpeed -= PickSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CrystalGeode>(), 20);
		obj.AddTile(16);
		obj.Register();
	}
}
