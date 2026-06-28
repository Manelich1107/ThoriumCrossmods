using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Geode;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GeodeGreaves : ModItem
{
	public static readonly float PickSpeed = 10f;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { PickSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 80, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 11;
	}

	public override void UpdateEquip(Player player)
	{
		player.pickSpeed -= PickSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CrystalGeode>(), 15);
		obj.AddTile(16);
		obj.Register();
	}
}
