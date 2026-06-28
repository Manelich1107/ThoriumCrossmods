using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SubspaceWings : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(160, 7.5f, 1f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.accessory = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleSubspaceWings, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(575, 20);
		donatorRecipe.AddIngredient(520, 5);
		donatorRecipe.AddIngredient(547, 5);
		donatorRecipe.AddIngredient(549, 5);
		donatorRecipe.AddIngredient(548, 5);
		donatorRecipe.AddIngredient(521, 5);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
