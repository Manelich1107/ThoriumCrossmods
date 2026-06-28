using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Valadium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ValadiumBreastPlate : ModItem
{
	public static readonly int SaveAmmoChance = 20;

	public static readonly int CritChance = 2;

	public static readonly int AttackSpeed = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { SaveAmmoChance, CritChance, AttackSpeed });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 13;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetCritChance(DamageClass.Ranged) += CritChance;
		player.GetAttackSpeed(DamageClass.Ranged) += (float)AttackSpeed / 100f;
		player.ammoCost80 = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 16);
		obj.AddTile(134);
		obj.Register();
	}
}
