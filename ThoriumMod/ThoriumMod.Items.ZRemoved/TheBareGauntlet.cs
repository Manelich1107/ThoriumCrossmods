using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

public class TheBareGauntlet : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.rare = -1;
	}
}
