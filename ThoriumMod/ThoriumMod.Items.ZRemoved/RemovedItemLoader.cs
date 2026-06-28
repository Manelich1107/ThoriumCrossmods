using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

public class RemovedItemLoader : ILoadable, IAutoload<AutoloadImpl>
{
	public void Load(Mod mod)
	{
		AddRemovedItem(mod, "DarksteelMace");
		AddRemovedItem(mod, "Firestormboots");
		AddRemovedItem(mod, "IgneousRock");
		AddRemovedItem(mod, "ScorchedBone");
		AddRemovedItem(mod, "MinotaurSkull");
		AddRemovedItem(mod, "MushymenStaff");
		AddRemovedItem(mod, "AstralBarrierWand");
		AddRemovedItem(mod, "Fertilizer");
		AddRemovedItem(mod, "ArcaneDust");
		AddRemovedItem(mod, "FalconeerCane");
		AddRemovedItem(mod, "SacrificialDagger");
		AddRemovedItem(mod, "HiveMind");
		AddRemovedItem(mod, "BloodFeasterStaff");
		AddRemovedItem(mod, "ApothecarysCyanVial");
		AddRemovedItem(mod, "ApothecarysScarletVial");
		AddRemovedItem(mod, "BeltoftheQuickResponse");
		AddRemovedItem(mod, "DewCollector");
		AddRemovedItem(mod, "SupportSash");
	}

	public void Unload()
	{
	}

	public static void AddRemovedItem(Mod mod, string name)
	{
		mod.AddContent((ILoadable)(object)new RemovedItem(name));
	}
}
