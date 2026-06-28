using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework;

public class WindAndBrassInstruments : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("Look");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			ModItem modItem = item.ModItem;
			if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod" && item.holdStyle > 0 && thorium.Call(new object[2] { "IsBardWeapon", item }) is (bool, byte) { Item1: not false } archetype && (archetype.Item2 == 1 || archetype.Item2 == 2))
			{
				return true;
			}
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		item.holdStyle = 8;
	}
}
