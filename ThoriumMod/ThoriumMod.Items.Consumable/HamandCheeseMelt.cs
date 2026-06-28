using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "Hamburger" })]
public class HamandCheeseMelt : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(199, 114, 46),
			new Color(237, 142, 121),
			new Color(255, 215, 76)
		});
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 50;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		wellFedDuration = 7200;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 30;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(108, 3600, true, false);
	}
}
