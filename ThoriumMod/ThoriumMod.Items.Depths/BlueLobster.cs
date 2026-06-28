using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;

namespace ThoriumMod.Items.Depths;

public class BlueLobster : CritterItemBase
{
	public override int NPCToSpawnOnUse => ModContent.NPCType<global::ThoriumMod.NPCs.Depths.BlueLobster>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 15, 0);
		((ModItem)this).Item.rare = 1;
	}
}
