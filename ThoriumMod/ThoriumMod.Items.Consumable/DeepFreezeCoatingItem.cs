using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Icy;

namespace ThoriumMod.Items.Consumable;

public class DeepFreezeCoatingItem : CoatingItem
{
	public override int CoatingBuff => ModContent.BuffType<DeepFreezeCoatingBuff>();

	public override int PrimaryIngredientType => ModContent.ItemType<IcyShard>();

	public override int PrimaryIngredientAmount => 3;

	public override void SafeSetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(0, 115, 190),
			new Color(75, 185, 255),
			new Color(190, 230, 255)
		};
	}
}
