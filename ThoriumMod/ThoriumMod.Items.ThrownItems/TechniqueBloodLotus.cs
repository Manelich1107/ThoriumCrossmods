using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueBloodLotus : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.BloodLotus;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 4;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<BloodCell>(), 5);
		return true;
	}
}
