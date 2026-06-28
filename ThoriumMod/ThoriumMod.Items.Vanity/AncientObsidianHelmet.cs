using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Granite;

namespace ThoriumMod.Items.Vanity;

[LegacyName(new string[] { "aObsidianHelmet" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AncientObsidianHelmet : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<GraniteHelmet>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
	}
}
