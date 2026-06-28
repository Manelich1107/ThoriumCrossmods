using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.SummonItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LivingWoodChestguard : ModItem
{
	private static readonly int FlatDamage = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { FlatDamage });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 3, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetDamage(DamageClass.Summon).Flat += FlatDamage;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LivingLeaf>(), 10);
		obj.AddIngredient(9, 20);
		obj.AddTile(18);
		obj.Register();
	}
}
