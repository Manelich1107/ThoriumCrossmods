using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Valadium;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueGravityWell : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.GravityWell;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 8);
		return true;
	}
}
