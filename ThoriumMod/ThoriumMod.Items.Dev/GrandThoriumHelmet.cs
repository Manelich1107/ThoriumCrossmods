using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GrandThoriumHelmet : DevItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GrandThoriumBreastPlate", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "GrandThoriumGreaves", (EquipType)2);
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadowSubtle = true;
	}
}
