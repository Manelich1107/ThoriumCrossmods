using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossThePrimordials;

public class DormantHammer : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.IsLavaImmuneRegardlessOfRarity[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 1);
		((ModItem)this).Item.rare = -1;
	}
}
