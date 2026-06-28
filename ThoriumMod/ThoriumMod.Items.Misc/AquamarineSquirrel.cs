using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs;

namespace ThoriumMod.Items.Misc;

public class AquamarineSquirrel : CritterItemBase
{
	public override int NPCToSpawnOnUse => ModContent.NPCType<global::ThoriumMod.NPCs.AquamarineSquirrel>();

	public override void SafeSetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<Aquamarine>();
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 0;
	}
}
