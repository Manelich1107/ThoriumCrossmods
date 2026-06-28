using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class ChiTea : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(45, 70, 30),
			new Color(80, 125, 55),
			new Color(110, 165, 75)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 75;
		EatStyle = FoodEatStyle.Drink;
		wellFedType = 26;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(106, 3600, true, false);
	}
}
