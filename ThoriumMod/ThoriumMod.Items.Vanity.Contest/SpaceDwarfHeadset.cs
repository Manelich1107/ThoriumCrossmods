using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpaceDwarfHeadset : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Beebo";

	public override void SafeSetStaticDefaults()
	{
		Sets.DrawFullHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<SpaceDwarfSuit>())
		{
			return legs.type == ModContent.ItemType<SpaceDwarfBoots>();
		}
		return false;
	}
}
