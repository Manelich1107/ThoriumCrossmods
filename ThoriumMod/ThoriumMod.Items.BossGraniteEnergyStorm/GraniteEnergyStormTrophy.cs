using Terraria.ModLoader;

namespace ThoriumMod.Items.BossGraniteEnergyStorm;

[LegacyName(new string[] { "EnergyStormTrophy" })]
public class GraniteEnergyStormTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 2;
	}
}
