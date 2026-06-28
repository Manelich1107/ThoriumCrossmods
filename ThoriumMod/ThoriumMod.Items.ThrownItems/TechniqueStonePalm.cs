using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Lodestone;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueStonePalm : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.StonePalm;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<LodeStoneIngot>(), 8);
		return true;
	}
}
