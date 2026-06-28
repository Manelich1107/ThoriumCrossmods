using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WeightedWinglets : ModItem
{
	public static readonly int MovementSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		if (player.controlDown && !player.controlUp)
		{
			player.maxFallSpeed *= (((Entity)player).wet ? 2.4f : 1.6f);
		}
		if (player.controlUp && !player.controlDown)
		{
			player.maxFallSpeed *= 0.4f;
			player.fallStart = (int)(((Entity)player).position.Y / 16f);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SteelToedBoots>(), 1);
		obj.AddIngredient(ModContent.ItemType<DriftBoots>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
