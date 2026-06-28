using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class Tamarind : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(56, 35, 17),
			new Color(183, 118, 62),
			new Color(253, 193, 131)
		});
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 5342;
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.buffType = 26;
		((ModItem)this).Item.buffTime = 18000;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
	}
}
