using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class BubbleTea : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(236, 198, 171),
			new Color(65, 52, 53),
			new Color(179, 149, 132)
		});
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Drink;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.buffType = 206;
		((ModItem)this).Item.buffTime = 54000;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 45, 0);
		((ModItem)this).Item.rare = 3;
	}
}
