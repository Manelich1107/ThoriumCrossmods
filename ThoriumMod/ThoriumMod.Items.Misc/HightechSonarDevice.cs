using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "AquaticSonarDevice" })]
public class HightechSonarDevice : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.sonarPotion = true;
	}
}
