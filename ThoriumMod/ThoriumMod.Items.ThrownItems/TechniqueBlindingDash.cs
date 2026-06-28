using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueBlindingDash : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.BlindingDash;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 4;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(502, 10);
		return true;
	}
}
