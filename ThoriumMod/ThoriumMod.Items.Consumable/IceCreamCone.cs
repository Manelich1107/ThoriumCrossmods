using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "IceCream" })]
public class IceCreamCone : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(252, 236, 193),
			new Color(240, 207, 124),
			new Color(196, 115, 66)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 50;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		wellFedDuration = 7200;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(7, 3600, true, false);
	}
}
