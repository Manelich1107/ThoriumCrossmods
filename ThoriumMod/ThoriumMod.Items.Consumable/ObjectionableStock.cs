using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "QuestionableRack" })]
public class ObjectionableStock : CookFoodItem
{
	public override void CookSetStaticDefaults()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(174, 66, 66),
			new Color(190, 90, 90),
			new Color(98, 23, 23)
		});
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<QuestionableStew>();
	}

	public override void CookSetDefaults()
	{
		foodHealLife = 75;
		EatStyle = FoodEatStyle.Food;
		wellFedType = 26;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override void EatFood(Player player, bool quickEat)
	{
		player.AddBuff(13, 3600, true, false);
	}
}
