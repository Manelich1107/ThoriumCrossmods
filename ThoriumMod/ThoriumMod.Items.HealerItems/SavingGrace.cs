using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SavingGrace : ThoriumItem
{
	public static readonly int HealingSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3]
	{
		HealingSpeed,
		ForgottenCrossNecklace.Defense,
		ForgottenCrossNecklace.DurationSeconds
	});

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accForgottenCrossNecklace = true;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += (float)HealingSpeed / 100f;
		thoriumPlayer.accVerdantOrnament = true;
		player.longInvince = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ForgottenCrossNecklace>(), 1);
		obj.AddIngredient(ModContent.ItemType<VerdantOrnament>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
