using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SlagStompers : ThoriumItem
{
	public static readonly int Damage = 20;

	public override void SetDefaults()
	{
		accDamage = $"{Damage} basic damage";
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 10, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.accRunSpeed = 6f;
		if (!player.sleeping.isSleeping && ((Entity)(object)player).IsOnStandableGround())
		{
			player.GetThoriumPlayer().accSlagStompers.Set(((ModItem)this).Item);
		}
	}
}
