using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueShadowDance : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.ShadowDance;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 8;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 6);
		return true;
	}
}
