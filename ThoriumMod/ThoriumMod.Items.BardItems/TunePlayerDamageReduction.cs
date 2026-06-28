using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TunePlayerDamageReduction : MusicPlayerUpgradedItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.String;

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<MusicPlayerDamageReduction>(), 1);
		return true;
	}
}
