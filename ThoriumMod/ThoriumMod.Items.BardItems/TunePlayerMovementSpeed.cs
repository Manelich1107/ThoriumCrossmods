using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TunePlayerMovementSpeed : MusicPlayerUpgradedItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Percussion;

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<MusicPlayerMovementSpeed>(), 1);
		return true;
	}
}
