using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.Items.Consumable;

public class Takoyaki : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(240, 215, 150),
			new Color(250, 230, 185),
			new Color(230, 100, 100)
		});
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.buffType = 206;
		((ModItem)this).Item.buffTime = 28800;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 15, 0);
		((ModItem)this).Item.rare = 2;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DumboOctopus>(), 1);
		obj.AddTile(96);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<PurpleDumboOctopus>(), 1);
		obj2.AddTile(96);
		obj2.Register();
	}
}
