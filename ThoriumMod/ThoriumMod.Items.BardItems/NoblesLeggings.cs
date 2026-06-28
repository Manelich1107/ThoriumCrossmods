using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NoblesLeggings : BardItem
{
	public static readonly int NoteDropChance = 5;

	public static readonly int MovementSpeed = 8;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { NoteDropChance, MovementSpeed });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetThoriumPlayer().bardResourceDropBoost += (float)NoteDropChance / 100f;
		player.moveSpeed += (float)MovementSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 12);
		obj.AddIngredient(175, 10);
		obj.AddTile(16);
		obj.Register();
	}
}
