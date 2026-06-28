using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Pets;

public class KellyPet : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(1242);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<KellyPetProjectile>();
		((ModItem)this).Item.buffType = ModContent.BuffType<KellyPetBuff>();
	}

	public override bool? UseItem(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		}
		return true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).AddRecipes();
		((ModItem)this).CreateRecipe(1).AddIngredient(75, 1).AddIngredient(1037, 1)
			.AddIngredient(1050, 1)
			.Register();
	}
}
