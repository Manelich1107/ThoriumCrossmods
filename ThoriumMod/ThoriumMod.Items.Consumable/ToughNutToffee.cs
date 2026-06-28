using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "CalciumShake" })]
public class ToughNutToffee : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(236, 221, 158),
			new Color(213, 102, 23),
			new Color(96, 48, 12)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 50;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		wellFedDuration = 7200;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 26;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(5, 3600, true, false);
	}
}
