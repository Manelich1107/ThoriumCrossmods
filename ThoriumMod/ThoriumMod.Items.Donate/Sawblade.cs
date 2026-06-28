using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class Sawblade : SawbladeItemBase
{
	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.damage = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 6);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.Sawblade>();
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleManHacker, ((ModItem)this).Type, 100);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 2);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
