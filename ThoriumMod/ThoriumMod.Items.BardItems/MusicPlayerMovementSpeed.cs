using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MusicPlayerMovementSpeed : MusicPlayerItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Percussion;

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1077, 5);
		return true;
	}
}
