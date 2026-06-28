using Terraria.ModLoader;

namespace ThoriumMod.Items.BossThePrimordials;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SlagMask : BossMaskItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 3;
	}
}
