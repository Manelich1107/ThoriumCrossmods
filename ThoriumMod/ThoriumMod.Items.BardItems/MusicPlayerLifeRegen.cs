using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MusicPlayerLifeRegen : MusicPlayerItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Wind;

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1084, 5);
		return true;
	}
}
