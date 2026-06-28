using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueMeteorStomp : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.MeteorStomp;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(117, 8);
		return true;
	}
}
