using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class Persimmon : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(255, 195, 67),
			new Color(255, 211, 135),
			new Color(255, 140, 31)
		});
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 5342;
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.buffType = 206;
		((ModItem)this).Item.buffTime = 18000;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 2;
	}
}
