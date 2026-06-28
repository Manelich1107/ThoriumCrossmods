using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

public class SkeletonRepellent : RepellentItem
{
	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SetRepellentBuff(ModContent.BuffType<SkeletonRepellentBuff>());
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(75, 70, 60),
			new Color(135, 130, 110),
			new Color(225, 220, 180)
		};
	}
}
