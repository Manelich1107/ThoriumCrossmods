using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "SupportLanternItem" })]
public class DemosGuidanceItem : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<DemosGuidance>(), ModContent.BuffType<DemosGuidanceBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleDemosGuidance, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1859, 1);
		donatorRecipe.AddIngredient(1431, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 12);
		donatorRecipe.AddIngredient(520, 4);
		donatorRecipe.AddIngredient(521, 4);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
