using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Dev;

[LegacyName(new string[] { "OrnateGypsyLoincloth" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WildLoincloth : DevItemBase
{
	private int legSlotFemale = -1;

	public override void Load()
	{
		if (!Main.dedServ)
		{
			legSlotFemale = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "Female_Legs", (EquipType)2, (ModItem)null, ((ModType)this).Name + "Female_Legs", (EquipTexture)null);
		}
	}

	public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
		if (!male)
		{
			equipSlot = legSlotFemale;
		}
	}
}
