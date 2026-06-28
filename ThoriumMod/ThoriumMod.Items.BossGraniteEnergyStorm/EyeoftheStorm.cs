using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossGraniteEnergyStorm;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class EyeoftheStorm : ThoriumItem
{
	public override void SetDefaults()
	{
		accDamage = "25 basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accEyeOfTheStorm.Set(((ModItem)this).Item);
	}
}
