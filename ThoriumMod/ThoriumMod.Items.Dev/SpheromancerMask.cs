using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpheromancerMask : DevItemBase
{
	private int headSlotFemale = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			headSlotFemale = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "Female_Head", (EquipType)0, (ModItem)null, ((ModType)this).Name + "Female_Head", (EquipTexture)null);
		}
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SpheromancerSuit", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SpheromancerPants", (EquipType)2);
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		if (!male)
		{
			equipSlot = headSlotFemale;
		}
	}
}
