using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MusicPlayerDamage : MusicPlayerItemBase
{
	public override BardInstrumentType InstrumentCategory => BardInstrumentType.Brass;

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(1073, 5);
		return true;
	}
}
