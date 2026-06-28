using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Bronze;

namespace ThoriumMod.Items.Consumable;

[LegacyName(new string[] { "GorganCoatingItem" })]
public class GorgonCoatingItem : CoatingItem
{
	public override int CoatingBuff => ModContent.BuffType<GorgonCoatingBuff>();

	public override int PrimaryIngredientType => ModContent.ItemType<BronzeAlloyFragments>();

	public override int PrimaryIngredientAmount => 1;

	public override void SafeSetStaticDefaults()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(90, 95, 60),
			new Color(170, 185, 110),
			new Color(245, 255, 195)
		};
	}
}
