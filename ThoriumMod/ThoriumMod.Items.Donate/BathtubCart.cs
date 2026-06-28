using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class BathtubCart : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToMount(ModContent.MountType<BathtubCartMount>());
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleBathtubCart, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(2343, 1);
		donatorRecipe.AddIngredient(336, 1);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
