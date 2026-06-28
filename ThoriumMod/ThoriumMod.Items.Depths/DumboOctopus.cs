using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;

namespace ThoriumMod.Items.Depths;

public class DumboOctopus : CritterItemBase
{
	public override int NPCToSpawnOnUse => ModContent.NPCType<global::ThoriumMod.NPCs.Depths.DumboOctopus>();

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 0;
	}
}
