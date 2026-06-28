using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Items.TestingOnly;

public class TrueSquirrelScarf : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool isvis)
	{
		player.maxTurrets += 999;
	}
}
