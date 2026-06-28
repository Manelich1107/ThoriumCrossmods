using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

public class AnnoyingMud : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = -1;
	}
}
