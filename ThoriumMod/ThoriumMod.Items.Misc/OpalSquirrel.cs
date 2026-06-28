using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Items.Misc;

public class OpalSquirrel : CritterItemBase
{
	public override int NPCToSpawnOnUse => ModContent.NPCType<global::ThoriumMod.NPCs.OpalSquirrel>();

	public override void SafeSetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<Opal>();
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 0;
	}
}
