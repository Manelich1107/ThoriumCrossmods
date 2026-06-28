using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Dread;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DreadGreaves : ModItem
{
	public static readonly int MovementSpeed = 20;

	public static readonly int AttackSpeed = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MovementSpeed, AttackSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 20, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		player.GetAttackSpeed(DamageClass.Melee) += (float)AttackSpeed / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DreadSoul>(), 14);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
