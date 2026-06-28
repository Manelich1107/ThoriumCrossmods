using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ChunkyHelmet : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.vanity = true;
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = false;
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<ChunkyMail>())
		{
			return legs.type == ModContent.ItemType<ChunkyGreaves>();
		}
		return false;
	}
}
