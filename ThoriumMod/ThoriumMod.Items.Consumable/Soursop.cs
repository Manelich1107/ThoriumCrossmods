using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class Soursop : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(236, 252, 205),
			new Color(200, 231, 145),
			new Color(23, 32, 23)
		});
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = 5342;
		((ModItem)this).Item.ResearchUnlockCount = 5;
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.buffType = 207;
		((ModItem)this).Item.buffTime = 18000;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 4;
	}
}
