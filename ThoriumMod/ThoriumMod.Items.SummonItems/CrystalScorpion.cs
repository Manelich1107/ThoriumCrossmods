using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class CrystalScorpion : ThoriumItem
{
	public static readonly int AccDamage = 25;

	public static readonly int SummonChance = 15;

	public static readonly int DamageBoost = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { SummonChance, DamageBoost });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accCrystalScorpion = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<PrehistoricArachnid>(), 1);
		obj.AddRecipeGroup(RecipeGroupID.Scorpions, 1);
		obj.AddIngredient(502, 8);
		obj.AddTile(114);
		obj.Register();
	}
}
