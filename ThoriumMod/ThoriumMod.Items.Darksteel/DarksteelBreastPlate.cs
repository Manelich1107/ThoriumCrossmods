using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Darksteel;

[LegacyName(new string[] { "iDarksteelBreastPlate" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DarksteelBreastPlate : ModItem
{
	public static readonly int MovementSpeed = 10;

	public static readonly int ArmorPenetration = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MovementSpeed, ArmorPenetration });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 7;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		player.GetArmorPenetration(DamageClass.Generic) += ArmorPenetration;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 20);
		obj.AddTile(16);
		obj.Register();
	}
}
