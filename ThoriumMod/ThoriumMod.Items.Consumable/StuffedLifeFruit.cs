using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "LifeFruitPlatter" })]
public class StuffedLifeFruit : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(254, 250, 77),
			new Color(169, 11, 0),
			new Color(11, 80, 0)
		});
	}

	public override void CookSetDefaults()
	{
		fullStomachDuration = 3600;
		foodHealLife = 100;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 4;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(113, 3600, true, false);
	}
}
