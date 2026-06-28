using Terraria.ModLoader;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.ModSupport.ModSupportModules;

[Autoload(/*Could not decode attribute arguments.*/)]
public class HelpfulHotkeysSupport : ModSupportModule
{
	public HelpfulHotkeysSupport()
		: base("HelpfulHotkeys")
	{
	}

	public override void PostSetupContent()
	{
		base.OtherMod.Call(new object[2]
		{
			"RegisterRecallItem",
			ModContent.ItemType<WishingGlass>()
		});
	}
}
