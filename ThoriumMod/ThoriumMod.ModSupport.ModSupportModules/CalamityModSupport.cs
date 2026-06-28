namespace ThoriumMod.ModSupport.ModSupportModules;

public class CalamityModSupport : ModSupportModule
{
	public CalamityModSupport()
		: base("CalamityMod")
	{
	}

	public override void PostSetupContent()
	{
		foreach (int miniBoss in ThoriumCacheHandler.MiniBosses)
		{
			base.OtherMod.Call(new object[2] { "DeclareMiniboss", miniBoss });
		}
	}
}
