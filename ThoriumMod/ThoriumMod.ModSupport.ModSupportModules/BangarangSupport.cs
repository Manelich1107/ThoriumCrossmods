using System.Collections.Generic;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class BangarangSupport : ModSupportModule
{
	private static Dictionary<int, BoomerangInfo> boomerangInfos;

	public override void SafeLoad()
	{
		boomerangInfos = new Dictionary<int, BoomerangInfo>();
	}

	public override void Unload()
	{
		boomerangInfos = null;
	}

	public BangarangSupport()
		: base("Bangarang")
	{
	}

	public static void RegisterBoomerang(int type, BoomerangInfo info)
	{
		if (boomerangInfos != null)
		{
			boomerangInfos[type] = info;
		}
	}

	public override void PostSetupContent()
	{
		foreach (KeyValuePair<int, BoomerangInfo> pair in boomerangInfos)
		{
			BoomerangInfo info = pair.Value;
			base.OtherMod.Call(new object[4] { pair.Key, info.projectileTypes, info.numBoomerangs, info.canUseItemFunc });
		}
	}
}
