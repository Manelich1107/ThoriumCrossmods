using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpheromancerSuit : DevItemBase
{
	private int backSlot = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
		}
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.IncludedCapeBack[((ModItem)this).Item.bodySlot] = backSlot;
		Sets.IncludedCapeBackFemale[((ModItem)this).Item.bodySlot] = backSlot;
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}
}
