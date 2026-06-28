using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TheRing : ThoriumItem
{
	public static readonly int FlatDamage = 2;

	public static readonly int ArmorPenetration = 2;

	public static readonly int CritChance = 4;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { FlatDamage, ArmorPenetration, CritChance });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage(DamageClass.Generic).Flat += FlatDamage;
		player.GetArmorPenetration(DamageClass.Generic) += ArmorPenetration;
		player.GetCritChance(DamageClass.Generic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		foreach (int item in ThoriumCacheHandler.GemRings)
		{
			recipe.AddIngredient(item, 1);
		}
		recipe.AddTile(114);
		recipe.Register();
	}
}
