using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Sandstone;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueSprint : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.Sprint;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 1;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<SandstoneIngot>(), 8);
		return true;
	}
}
