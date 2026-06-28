using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LegendaryGreaves : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Amber";

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 18;
	}
}
