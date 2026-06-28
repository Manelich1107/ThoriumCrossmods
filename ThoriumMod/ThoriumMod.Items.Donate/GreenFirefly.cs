using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GreenFirefly : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<AmnesiacPet>(), ModContent.BuffType<AmnesiacBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleGreenFirefly, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(501, 30);
		donatorRecipe.AddIngredient(549, 5);
		donatorRecipe.AddTile(125);
		donatorRecipe.Register();
	}
}
