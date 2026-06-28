using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

public class ExplosiveCoatingItem : CoatingItem
{
	public override int CoatingBuff => ModContent.BuffType<ExplosiveCoatingBuff>();

	public override int PrimaryIngredientType => 175;

	public override int PrimaryIngredientAmount => 2;

	public override void SafeSetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(235, 30, 0),
			new Color(255, 170, 0),
			new Color(255, 215, 50)
		};
	}
}
