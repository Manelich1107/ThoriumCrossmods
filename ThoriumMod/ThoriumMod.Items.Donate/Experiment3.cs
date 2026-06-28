using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class Experiment3 : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<Experiment3Pet>(), ModContent.BuffType<Experiment3Buff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleExperiment3, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(763, 20);
		donatorRecipe.AddIngredient(2015, 1);
		donatorRecipe.AddIngredient(492, 1);
		donatorRecipe.AddIngredient(538, 1);
		donatorRecipe.AddTile(301);
		donatorRecipe.Register();
	}
}
