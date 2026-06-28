using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Bronze;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BronzeGreaves : ThoriumItem
{
	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 7;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
		player.moveSpeed += 0.1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 16);
		obj.AddTile(16);
		obj.Register();
	}
}
