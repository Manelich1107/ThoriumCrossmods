using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpaceDwarfSuit : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Beebo";

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
	}
}
