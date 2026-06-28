using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class Mangosteen : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(255, 255, 255),
			new Color(247, 241, 238),
			new Color(221, 202, 197)
		});
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 5342;
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.buffType = 207;
		((ModItem)this).Item.buffTime = 18000;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 4;
	}
}
