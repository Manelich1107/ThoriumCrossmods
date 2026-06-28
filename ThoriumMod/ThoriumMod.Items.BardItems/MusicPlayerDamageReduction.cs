using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MusicPlayerDamageReduction : MusicPlayerItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.String;

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1079, 5);
		return true;
	}
}
