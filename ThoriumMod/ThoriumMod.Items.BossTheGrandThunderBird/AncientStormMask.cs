using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "AncientBirdMask" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AncientStormMask : BossMaskItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.DrawFullHair[((ModItem)this).Item.headSlot] = true;
		Sets.DrawHead[((ModItem)this).Item.headSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.expert = true;
	}
}
