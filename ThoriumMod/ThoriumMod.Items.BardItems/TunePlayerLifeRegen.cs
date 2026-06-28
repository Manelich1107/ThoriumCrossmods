using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TunePlayerLifeRegen : MusicPlayerUpgradedItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Wind;

	public override void SafeSetBardDefaults()
	{
		((ModItem)this).Item.rare = 5;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<MusicPlayerLifeRegen>(), 1);
		return true;
	}
}
