using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueSmokeBomb : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.SmokeBomb;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1168, 10);
		return true;
	}
}
