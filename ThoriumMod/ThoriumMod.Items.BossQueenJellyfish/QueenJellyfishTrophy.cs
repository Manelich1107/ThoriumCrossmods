using Terraria.ModLoader;

namespace ThoriumMod.Items.BossQueenJellyfish;

public class QueenJellyfishTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 1;
	}
}
