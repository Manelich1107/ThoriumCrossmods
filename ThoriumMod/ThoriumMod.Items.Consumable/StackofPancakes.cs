using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "SliceofCake" })]
public class StackofPancakes : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(255, 232, 130),
			new Color(205, 100, 49),
			new Color(173, 72, 30)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 50;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		wellFedDuration = 7200;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(3, 3600, true, false);
	}
}
