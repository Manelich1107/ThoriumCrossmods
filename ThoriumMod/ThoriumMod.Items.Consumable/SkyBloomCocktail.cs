using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class SkyBloomCocktail : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(60, 160, 255),
			new Color(65, 110, 255),
			new Color(0, 60, 255)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 75;
		EatStyle = FoodEatStyle.Drink;
		wellFedType = 26;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(8, 3600, true, false);
	}
}
