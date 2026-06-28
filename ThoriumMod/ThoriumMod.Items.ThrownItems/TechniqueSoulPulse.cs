using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueSoulPulse : TechniqueItemBase
{
	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.SoulPulse;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 2;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 8);
		return true;
	}
}
