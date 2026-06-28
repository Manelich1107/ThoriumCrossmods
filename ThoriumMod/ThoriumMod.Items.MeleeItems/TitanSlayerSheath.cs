using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Items.MeleeItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanSlayerSheath : SwordSheathBase
{
	public override SheathData SheathData => SheathDataLoader.Get<TitanSlayerSheathData>();

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(new object[2]
	{
		DamageMultiplierToString(),
		CooldownToString()
	});

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LeatherSheath>(), 1);
		obj.AddIngredient(ModContent.ItemType<AbyssalChitin>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
