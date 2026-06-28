using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ChaoticMarble : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<ChaoticMarblePet>(), ModContent.BuffType<ChaoticMarbleBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleChaoticMarble, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(182, 1);
		donatorRecipe.AddIngredient(521, 10);
		donatorRecipe.AddTile(125);
		donatorRecipe.Register();
	}
}
