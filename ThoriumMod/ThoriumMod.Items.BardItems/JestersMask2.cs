using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersMask2 : JestersMask
{
	public override bool IsCorruption => true;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersMask>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<JestersShirt2>())
		{
			return legs.type == ModContent.ItemType<JestersLeggings2>();
		}
		return false;
	}
}
