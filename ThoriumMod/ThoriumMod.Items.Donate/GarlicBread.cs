using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GarlicBread : FoodItemBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(245, 215, 79),
			new Color(164, 65, 4),
			new Color(168, 230, 29)
		});
	}

	public override void SafeSetDefaults()
	{
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).width = 24;
		((ModItem)this).Item.buffType = 207;
		((ModItem)this).Item.buffTime = 21600;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
	}
}
