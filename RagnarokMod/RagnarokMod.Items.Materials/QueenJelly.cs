using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RagnarokMod.Items.Materials;

public class QueenJelly : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Sets.FoodParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(255, 0, 255),
			new Color(175, 0, 175),
			new Color(255, 80, 210)
		};
		Sets.IsFood[((ModItem)this).Type] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToFood(22, 22, 206, 18000, false, 17);
		((Entity)((ModItem)this).Item).width = 16;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLightRedBuyPrice;
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.potion = true;
	}

	public override void OnConsumeItem(Player player)
	{
		player.Heal(100);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(4).AddIngredient<QueenJelly>(1).AddIngredient(1134, 3)
			.AddIngredient(3111, 9)
			.AddTile(13)
			.Register();
	}
}
