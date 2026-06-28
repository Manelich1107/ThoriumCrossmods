using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueShadowClone : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.ShadowClone;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 8;
	}
}
