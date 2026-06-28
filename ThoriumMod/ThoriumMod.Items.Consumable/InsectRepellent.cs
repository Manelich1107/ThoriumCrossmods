using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "BugRepellent" })]
public class InsectRepellent : RepellentItem
{
	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SetRepellentBuff(ModContent.BuffType<InsectRepellentBuff>());
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(20, 75, 0),
			new Color(50, 160, 0),
			new Color(75, 255, 0)
		};
	}
}
