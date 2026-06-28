using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

public class TechniqueLastStand : TechniqueItemBase
{
	public static readonly int BuffDuration = 15;

	public static readonly int DamageAndSpeedIncrease = 30;

	public override ThrowerTechniqueType TechniqueType => ThrowerTechniqueType.LastStand;

	public override LocalizedText DefaultDescription => base.DefaultDescription.WithFormatArgs(new object[2] { BuffDuration, DamageAndSpeedIncrease });

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.rare = 10;
	}

	public override bool ModifyDefaultRecipe(Recipe recipe)
	{
		recipe.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 8);
		return true;
	}
}
