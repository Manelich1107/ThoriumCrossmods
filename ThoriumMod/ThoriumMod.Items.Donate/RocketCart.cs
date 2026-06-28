using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "RocketCartItem" })]
public class RocketCart : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToMount(ModContent.MountType<RocketCartMount>());
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 16;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
	}
}
