using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueHiddenBlade : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.HiddenBlade;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
	}
}
