using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class PrehistoricArachnid : ThoriumItem
{
	public static readonly int AccDamage = 20;

	public static readonly int SummonChance = 10;

	public static readonly int DamageBoost = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { SummonChance, DamageBoost });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accPrehistoricArachnid = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LivingWoodSap>(), 1);
		obj.AddIngredient(ModContent.ItemType<IncubatedEgg>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
