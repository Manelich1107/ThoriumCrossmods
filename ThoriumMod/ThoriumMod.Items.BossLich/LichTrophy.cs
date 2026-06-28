using Terraria.ModLoader;

namespace ThoriumMod.Items.BossLich;

public class LichTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 7;
	}
}
