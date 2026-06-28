using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

public class TesterText : BardItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetBardDefaults()
	{
		((ModItem)this).Item.damage = 20;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.rare = -1;
	}
}
