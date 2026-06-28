using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity.Contest;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MaroonMageRobe : ContestVanityItemBase
{
	private int legSlot = -1;

	public override int ContestYear => 2024;

	public override string SetCreator => "Comic";

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Legs", (EquipType)2, (ModItem)null, ((ModType)this).Name + "_Legs", (EquipTexture)null);
		}
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
		if (legSlot != -1)
		{
			Sets.HidesBottomSkin[legSlot] = true;
		}
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 7;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		robes = true;
		equipSlot = legSlot;
	}
}
