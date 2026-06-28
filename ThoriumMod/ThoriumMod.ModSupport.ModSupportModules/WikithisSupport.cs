using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class WikithisSupport : ModSupportModule
{
	public WikithisSupport()
		: base("Wikithis")
	{
	}

	public override void PostSetupContent()
	{
		if (!Main.dedServ)
		{
			base.OtherMod.Call(new object[3]
			{
				"AddModURL",
				((ModType)this).Mod,
				"https://thoriummod.wiki.gg/wiki/{}"
			});
		}
	}
}
