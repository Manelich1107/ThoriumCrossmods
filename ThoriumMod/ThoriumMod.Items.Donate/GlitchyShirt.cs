using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GlitchyShirt : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.HidesTopSkin[((ModItem)this).Item.bodySlot] = true;
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = true;
		Sets.HidesArms[((ModItem)this).Item.bodySlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(0);
		((ModItem)this).Item.vanity = true;
	}
}
