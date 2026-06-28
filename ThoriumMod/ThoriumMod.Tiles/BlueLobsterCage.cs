using Terraria.ModLoader;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class BlueLobsterCage : LobsterCageBase
{
	public override void SafeSetStaticDefaults()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ModTile)this).AddMapEntry(AnimalCage6x3Base.MapColor, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.BlueLobsterCage>()).DisplayName);
	}
}
