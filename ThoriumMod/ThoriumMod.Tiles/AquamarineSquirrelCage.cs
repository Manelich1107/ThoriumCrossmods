using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class AquamarineSquirrelCage : SquirrelCageBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Sets.CritterCageLidStyle[((ModBlockType)this).Type] = 2;
		((ModTile)this).AddMapEntry(AnimalCage6x3Base.MapColor, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.AquamarineSquirrelCage>()).DisplayName);
	}
}
