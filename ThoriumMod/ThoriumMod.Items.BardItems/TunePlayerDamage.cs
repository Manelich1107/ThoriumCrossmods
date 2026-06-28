using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TunePlayerDamage : MusicPlayerUpgradedItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Brass;

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<MusicPlayerDamage>(), 1);
		return true;
	}
}
