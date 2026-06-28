using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class InfernoLordsFocus : ThoriumItem
{
	public static readonly int AccDamage = 15;

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accInfernoLordsFocus = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleInfernoLordsFocus, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<Crietz>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
