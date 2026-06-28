using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework;

public class ElectronicInstruments : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && thorium.Call(new object[2] { "IsBardWeapon", item }) is (bool, byte) { Item1: not false, Item2: 5 })
		{
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		if (ModLoader.HasMod("Look"))
		{
			ModItem modItem = item.ModItem;
			if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod" && item.holdStyle > 0)
			{
				item.holdStyle = 8;
			}
		}
	}
}
