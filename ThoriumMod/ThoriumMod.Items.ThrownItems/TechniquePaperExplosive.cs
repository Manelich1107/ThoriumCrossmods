using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniquePaperExplosive : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.StickyExplosive;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 3;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(175, 8);
		return true;
	}
}
