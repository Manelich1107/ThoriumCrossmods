using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpaceDwarfBeard : ContestVanityItemBase
{
	public override int ContestYear => 2024;

	public override string SetCreator => "Beebo";

	public override void SafeSetStaticDefaults()
	{
		Sets.UseHairColor[((ModItem)this).Item.beardSlot] = true;
	}

	public override void SafeSetDefaults()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.color = Main.LocalPlayer.hairColor;
	}
}
