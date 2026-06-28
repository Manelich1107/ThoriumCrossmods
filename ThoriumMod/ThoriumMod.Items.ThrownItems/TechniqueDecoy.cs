using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueDecoy : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.Decoy;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<LivingLeaf>(), 10);
		return true;
	}
}
