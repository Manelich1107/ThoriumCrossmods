using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

public class SporeCoatingItem : CoatingItem
{
	public override int CoatingBuff => ModContent.BuffType<SporeCoatingBuff>();

	public override int PrimaryIngredientType => 183;

	public override int PrimaryIngredientAmount => 3;

	public override void SafeSetStaticDefaults()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(50, 50, 255),
			new Color(110, 110, 255),
			new Color(195, 195, 255)
		};
	}
}
