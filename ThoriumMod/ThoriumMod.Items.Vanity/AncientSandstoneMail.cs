using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Sandstone;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AncientSandstoneMail : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<SandStoneMail>();
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.vanity = true;
	}
}
