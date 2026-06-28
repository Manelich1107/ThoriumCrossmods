using Terraria.ModLoader;

namespace ThoriumMod.Items.BossViscount;

public class ViscountTrophy : TrophyItemBase
{
	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.placeStyle = 10;
	}
}
