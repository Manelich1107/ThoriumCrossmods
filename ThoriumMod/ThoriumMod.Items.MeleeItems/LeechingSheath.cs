using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.MeleeItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LeechingSheath : SwordSheathBase
{
	public static readonly int MissingHealthHeal = 10;

	public override SheathData SheathData => SheathDataLoader.Get<LeechingSheathData>();

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(new object[3]
	{
		DamageMultiplierToString(),
		CooldownToString(),
		MissingHealthHeal
	});

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LeatherSheath>(), 1);
		obj.AddIngredient(ModContent.ItemType<BloodCell>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
