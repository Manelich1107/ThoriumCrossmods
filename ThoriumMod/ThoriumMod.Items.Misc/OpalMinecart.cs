using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Items.Misc;

public class OpalMinecart : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToMount(ModContent.MountType<OpalMinecartMount>());
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(2343, 1);
		obj.AddIngredient(ModContent.ItemType<LargeOpal>(), 1);
		obj.AddTile(16);
		obj.Register();
	}
}
