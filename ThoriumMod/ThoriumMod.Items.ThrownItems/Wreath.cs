using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class Wreath : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 5, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.ThrownVelocity += 0.1f;
		if (player.HeldItem.CountsAsClass(DamageClass.Throwing))
		{
			player.moveSpeed += 0.1f;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LivingLeaf>(), 10);
		obj.AddIngredient(9, 10);
		obj.AddTile(18);
		obj.Register();
	}
}
