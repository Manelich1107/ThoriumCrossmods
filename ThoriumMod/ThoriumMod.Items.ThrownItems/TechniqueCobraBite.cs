using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueCobraBite : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.CobraBite;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 7;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1006, 6);
		return true;
	}
}
