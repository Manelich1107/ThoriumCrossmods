using Terraria.ModLoader;

namespace ThoriumMod.Items.BossForgottenOne;

[LegacyName(new string[] { "AbyssionTrophy" })]
public class ForgottenOneTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 3;
	}
}
